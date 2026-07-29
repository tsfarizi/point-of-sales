# Arsitektur

## Daftar Isi

- [Vertical Slice Architecture](#vertical-slice-architecture)
- [Solves Project Structure](#solves-project-structure)
- [Solution Projects](#solution-projects)
- [Layer Responsibilities](#layer-responsibilities)
- [Dependency Rule](#dependency-rule)
- [Event Bus Pattern](#event-bus-pattern)
- [Data Flow](#data-flow)
- [Database Context](#database-context)

---

## Vertical Slice Architecture

Aplikasi ini mengorganisasi kode berdasarkan **feature** (vertical slice), bukan berdasarkan technical layer (horizontal). Setiap feature bersifat self-contained dan independen.

### Mengapa Vertical Slice Architecture

| Keuntungan | Penjelasan |
|-----------|------------|
| **Feature Isolation** | Perubahan pada satu feature tidak mempengaruhi feature lain |
| **Clear Boundaries** | Setiap slice memiliki data, logic, dan UI sendiri |
| **Easy Deletion** | Seluruh feature dapat dihapus tanpa side effects |
| **Focused Testing** | Test secara langsung map ke feature behavior |
| **High Cohesion** | Kode yang berubah bersama terorganisasi bersama |
| **Low Coupling** | Feature berkomunikasi melalui event bus, bukan direct reference |

---

## Solves Project Structure

```
pos/
  Pos.sln
  Pos.Core/                        # Shared kernel - zero dependencies
  Pos.Infrastructure/              # Infrastructure implementations
  Pos.Web/                         # Web application - all features
    Features/
      Authentication/              # Slice: Auth
      ProductCatalog/              # Slice: Products & Categories
      StockManagement/             # Slice: Inventory
      PointOfSale/                 # Slice: Transactions
      TransactionHistory/          # Slice: History & Reports
    Api/                           # Minimal API endpoints
    Pages/                         # Shared Razor Pages
    Data/                          # EF Core DbContext
    wwwroot/                       # Static files (CSS, JS)
  Pos.Tests/                       # Tests mirroring feature structure
  tests/e2e/                       # HTTP test files
  docs/                            # Documentation
```

---

## Solution Projects

| Project | Target | Dependencies | Purpose |
|---------|--------|-------------|---------|
| **Pos.Core** | net8.0 | None | Shared kernel: domain events, message bus interfaces |
| **Pos.Infrastructure** | net8.0 | Pos.Core, EF Core SQLite | Infrastructure implementations |
| **Pos.Web** | net8.0 | Pos.Core, Pos.Infrastructure, BCrypt.Net-Next | Web application, all features |
| **Pos.Tests** | net8.0 | All projects, xUnit, Moq, EF Core InMemory | Unit & integration tests |

### Dependency Graph

```mermaid
graph BT
    Core["Pos.Core<br/><i>zero dependencies</i>"]
    Infrastructure["Pos.Infrastructure<br/><i>EF Core, MessageBus</i>"]
    Web["Pos.Web<br/><i>All features, API, UI</i>"]
    Tests["Pos.Tests<br/><i>xUnit, Moq</i>"]

    Infrastructure --> Core
    Web --> Infrastructure
    Web --> Core
    Tests --> Web
    Tests --> Infrastructure
    Tests --> Core

    style Core fill:#4a9,stroke:#333,color:#000
    style Infrastructure fill:#5bf,stroke:#333,color:#000
    style Web fill:#f90,stroke:#333,color:#000
    style Tests fill:#ccc,stroke:#333,color:#000
```

---

## Layer Responsibilities

### Core

Domain entities, value objects, dan pure business rules. **Tidak ada dependensi** pada infrastructure atau UI.

```
Pos.Core/Shared/
  DomainEvent.cs         - Abstract base record untuk semua domain events
  IMessageBus.cs         - Interface untuk event publishing
  IEventHandler.cs       - Generic interface untuk event handling
```

**Aturan Core:**
- Tidak ada `using` dari namespace infrastruktur atau UI
- Hanya berisi pure data structures dan business rules
- Dapat di-reference oleh semua project lain

### Port

Interface contracts yang didefinisikan oleh inner layers. Adapters mengimplementasi interface ini.

```
Features/Feature/Port/
  IXxxRepository.cs      - Data access contracts
  IXxxService.cs         - External service contracts
```

**Port Interfaces dalam Proyek:**

| Feature | Port Interfaces |
|---------|----------------|
| Authentication | `IUserRepository`, `IPasswordHasher` |
| ProductCatalog | `IProductRepository`, `ICategoryRepository` |
| StockManagement | `IStockRepository`, `IStockMovementRepository` |
| PointOfSale | `ITransactionRepository`, `IPaymentProcessor` |
| TransactionHistory | `ITransactionRecordRepository`, `IReportGenerator` |

### Adapter

Implementasi infrastruktur dari Port interfaces. EF Core repositories, external API clients, dll.

```
Features/Feature/Adapter/
  EfXxxRepository.cs     - Entity Framework implementations
  XxxService.cs          - External service adapters
```

### Flow

Use case orchestration. Commands, queries, handlers, validators, dan domain events.

```
Features/Feature/Flow/
  XxxCommand.cs          - Input record untuk write operations
  XxxQuery.cs            - Input record untuk read operations
  XxxHandler.cs          - Use case implementation
  XxxValidator.cs        - Input validation logic
  XxxEvent.cs            - Domain event published setelah successful operations
```

### Pages

Razor Pages yang meng-compose Flow handlers menjadi HTTP endpoints. Thin controllers yang delegate ke handlers.

```
Features/Feature/Pages/
  Index.cshtml           - Razor markup
  Index.cshtml.cs        - PageModel (HTTP binding, handler invocation)
```

### Api

Minimal API endpoints yang meng-expose REST API untuk integrasi external.

```
Api/
  AuthApi.cs             - Authentication endpoints
  ProductApi.cs          - Product CRUD endpoints
  StockApi.cs            - Stock management endpoints
  TransactionApi.cs      - Transaction endpoints
  ReportApi.cs           - Report endpoints
```

---

## Dependency Rule

Dependencies mengalir inward only:

```mermaid
graph LR
    Pages["Pages / Api"]
    Flow["Flow"]
    Port["Port"]
    Adapter["Adapter"]
    Core["Core"]

    Pages -->|calls| Flow
    Flow -->|depends on| Port
    Adapter -->|implements| Port
    Flow -->|uses| Core

    style Core fill:#4a9,stroke:#333,color:#000
    style Port fill:#5bf,stroke:#333,color:#000
    style Adapter fill:#f90,stroke:#333,color:#000
    style Flow fill:#fc0,stroke:#333,color:#000
    style Pages fill:#ccc,stroke:#333,color:#000
```

| Relationship | Direction | Explanation |
|-------------|-----------|-------------|
| Pages/Api → Flow | Outward → Inward | UI memanggil use case handlers |
| Flow → Port | Inward ← Outward | Handlers depend pada interface contracts |
| Adapter → Port | Outward → Inward | Adapters mengimplementasi interfaces |
| Core → (nothing) | No deps | Core tidak bergantung pada apapun |
| Flow → Core | Inward ← Inward | Handlers menggunakan domain types |

**Melanggar Dependency Rule:**
- Adapter tidak boleh depend ke Pages/Flow
- Core tidak boleh depend ke Port/Adapter/Flow/Pages
- Flow tidak boleh depend ke Adapter langsung (hanya melalui Port)

---

## Event Bus Pattern

Cross-slice communication menggunakan in-process message bus:

### Mechanism

1. Handler mem-publish `DomainEvent` via `IMessageBus`
2. `InProcessMessageBus` resolve semua `IEventHandler<T>` dari DI container
3. Setiap handler memproses event secara independent

### Domain Events

| Event | Published By | Handled By | Purpose |
|-------|-------------|------------|---------|
| `UserLoggedInEvent` | `LoginHandler` | (none) | Audit trail |
| `ProductCreatedEvent` | `CreateProductHandler` | (none) | Notification |
| `ProductUpdatedEvent` | `UpdateProductHandler` | (none) | Notification |
| `StockAdjustedEvent` | `AdjustStockHandler` | (none) | Notification |
| `StockDepletedEvent` | `AdjustStockHandler` | (none) | Low stock alert |
| `TransactionCompletedEvent` | `CompleteTransactionHandler` | `HandleTransactionCompleted` | Create transaction record |

### Event Bus Implementation

```csharp
// Pos.Infrastructure/MessageBus/InProcessMessageBus.cs
public class InProcessMessageBus : IMessageBus
{
    private readonly IServiceProvider _serviceProvider;

    public async Task PublishAsync<TEvent>(TEvent domainEvent) where TEvent : DomainEvent
    {
        var handlers = _serviceProvider.GetServices<IEventHandler<TEvent>>();
        foreach (var handler in handlers)
            await handler.HandleAsync(domainEvent);
    }
}
```

### Mengapa Event Bus

- **Decoupling**: Slices tidak perlu reference langsung satu sama lain
- **Extensibility**: Handler baru dapat ditambahkan tanpa mengubah publisher
- **Single Responsibility**: Setiap handler hanya peduli dengan event yang relevan
- **Testability**: Event handlers dapat di-unit test secara independent

---

## Data Flow

### Write Operation (Create Product)

```mermaid
sequenceDiagram
    participant C as Client
    participant API as ProductApi
    participant H as CreateProductHandler
    participant V as ProductValidator
    participant R as IProductRepository
    participant E as IMessageBus

    C->>API: POST /api/products
    API->>H: HandleAsync(CreateProductCommand)
    H->>V: Validate(command)
    V-->>H: Valid
    H->>R: AddAsync(product)
    R-->>H: Product
    H->>E: PublishAsync(ProductCreatedEvent)
    H-->>API: Product
    API-->>C: 201 Created
```

### Read Operation (Get Products)

```mermaid
sequenceDiagram
    participant C as Client
    participant API as ProductApi
    participant H as GetProductsHandler
    participant R as IProductRepository

    C->>API: GET /api/products?search=indomie
    API->>H: HandleAsync(GetProductsQuery)
    H->>R: GetAllAsync(searchTerm, categoryId)
    R-->>H: List of Product
    H-->>API: List of Product
    API-->>C: 200 OK
```

### Event Flow (Transaction Completed)

```mermaid
sequenceDiagram
    participant C as Client
    participant API as TransactionApi
    participant H as CompleteTransactionHandler
    participant R as ITransactionRepository
    participant P as IPaymentProcessor
    participant E as IMessageBus
    participant TH as HandleTransactionCompleted
    participant TR as ITransactionRecordRepository

    C->>API: POST /api/transactions/{id}/complete
    API->>H: HandleAsync(CompleteTransactionCommand)
    H->>R: GetByIdAsync(id)
    R-->>H: Transaction
    H->>P: ProcessPaymentAsync(...)
    P-->>H: PaymentResult
    H->>R: UpdateAsync(transaction)
    H->>E: PublishAsync(TransactionCompletedEvent)
    E->>TH: HandleAsync(event)
    TH->>TR: AddAsync(record)
    TH-->>E: Done
    H-->>API: Transaction
    API-->>C: 200 OK
```

### Authentication Flow

```mermaid
sequenceDiagram
    participant C as Client
    participant API as AuthApi
    participant H as LoginHandler
    participant UR as IUserRepository
    participant PH as IPasswordHasher
    participant E as IMessageBus
    participant Auth as HttpContext

    C->>API: POST /api/auth/login
    API->>H: HandleAsync(LoginCommand)
    H->>UR: GetByUsernameAsync(username)
    UR-->>H: User
    H->>PH: VerifyPassword(password, hash)
    PH-->>H: true
    H->>E: PublishAsync(UserLoggedInEvent)
    H-->>API: User
    API->>Auth: SignInAsync(claims)
    Auth-->>C: 200 OK + Set-Cookie
```

---

## Database Context

### Dual DbContext

Proyek memiliki dua DbContext:

| DbContext | Location | Purpose |
|-----------|----------|---------|
| `PosDbContext` | Pos.Infrastructure/Persistence/ | Minimal context (unused in practice) |
| `AppDbContext` | Pos.Web/Data/ | Full context with entity configuration |

Semua data access dalam aplikasi menggunakan `AppDbContext`.

### Entity Relationships

```mermaid
erDiagram
    User ||--o{ Transaction : "creates"
    Category ||--o{ Product : "has"
    Product ||--|| Stock : "has"
    Product ||--o{ TransactionItem : "sold in"
    Stock ||--o{ StockMovement : "tracks"
    Transaction ||--o{ TransactionItem : "contains"
    Transaction ||--o| TransactionRecord : "recorded as"
    TransactionRecord ||--o{ TransactionRecordItem : "contains"
```

### Key Design Decisions

| Decision | Choice | Rationale |
|----------|--------|-----------|
| Primary Keys | `Guid` | Unique across distributed systems |
| Monetary Values | `decimal(18,2)` | Precision for currency |
| Soft Delete | `IsActive` flag on Product | Preserve referential integrity |
| Transaction Number | `TRX-YYYYMMDD-HHMMSS-XXXXXX` | Human-readable, unique |
| SKU Format | `XXX-000` (3 alpha, dash, 3 digit) | Standardized product identification |

Lihat [database.md](database.md) untuk schema lengkap dan ERD.
