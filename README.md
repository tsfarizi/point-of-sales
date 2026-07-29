# POS System

Sistem Point of Sale (POS) untuk operasi ritel, dibangun dengan .NET 8, Razor Pages, dan Vertical Slice Architecture. Mendukung manajemen produk, pelacakan inventori, pemrosesan transaksi penjualan, serta laporan harian.

## Daftar Isi

- [Fitur](#fitur)
- [Tech Stack](#tech-stack)
- [Arsitektur](#arsitektur)
- [Memulai](#memulai)
- [Struktur Proyek](#struktur-proyek)
- [Panduan Pengujian](#panduan-pengujian)
- [Dokumentasi](#dokumentasi)
- [Contributing](#contributing)

## Fitur

| Modul | Deskripsi |
|-------|-----------|
| **Authentication** | Login/logout dengan cookie-based auth, role-based access (Cashier, Manager, Admin) |
| **Product Catalog** | CRUD produk dan kategori, validasi SKU format `XXX-000`, pencarian dan filter |
| **Stock Management** | Pelacakan inventori, penyesuaian stok, riwayat pergerakan, alert stok minimum |
| **Point of Sale** | Keranjang belanja, transaksi, pemrosesan pembayaran (Cash, Credit/Debit Card, Digital Wallet) |
| **Transaction History** | Riwayat transaksi, detail transaksi, laporan penjualan harian dengan export JSON |

## Tech Stack

| Layer | Teknologi |
|-------|-----------|
| Framework | .NET 8 / ASP.NET Core |
| UI | Razor Pages (server-rendered HTML) |
| Database | SQLite via Entity Framework Core 8.0.0 |
| Password Hashing | BCrypt.Net-Next 4.0.3 |
| Testing | xUnit 2.6.2, Moq 4.20.70, EF Core InMemory 8.0.0 |
| Frontend | CSS Custom Properties (oklch color space), Vanilla JavaScript |
| Authentication | Cookie-based with claims |

## Arsitektur

Aplikasi ini mengikuti **Vertical Slice Architecture (VSA)** dengan prinsip Clean Architecture:

- **Pos.Core** - Shared kernel: domain events, message bus interface (tanpa dependensi)
- **Pos.Infrastructure** - Implementasi infrastruktur (EF Core persistence, in-process message bus)
- **Pos.Web** - Aplikasi web terorganisasi per feature slice
- **Pos.Tests** - Unit dan integration tests

Setiap feature slice bersifat self-contained dengan direktori Core, Port, Adapter, Flow, dan Pages.

Lihat [docs/architecture.md](docs/architecture.md) untuk penjelasan lengkap.

## Memulai

### Prasyarat

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Instalasi

```bash
git clone <repo-url>
cd pos
dotnet restore
```

### Menjalankan

```bash
dotnet run --project Pos.Web
```

Aplikasi tersedia di:
- HTTPS: `https://localhost:7001`
- HTTP: `http://localhost:5001`

### User Default

| Username | Password | Role | Nama Lengkap |
|----------|----------|------|--------------|
| `admin` | `admin123` | Admin | Administrator |
| `cashier` | `cashier123` | Cashier | Cashier User |

### Data Seed

Aplikasi secara otomatis melakukan seed data saat pertama kali dijalankan:
- 3 kategori: Food, Beverages, Electronics
- 10 produk (Indomie Goreng, Indomie Rebus, Nasi Kucing, dll)
- 100 unit stok per produk (minimum 10)

Lihat [docs/database.md](docs/database.md) untuk detail lengkap data seed.

## Struktur Proyek

```
pos/
  Pos.sln                          - Solution file
  README.md                        - Dokumentasi utama
  .gitignore                       - Git ignore rules
  docs/
    architecture.md                - Penjelasan arsitektur VSA
    api.md                         - Referensi API lengkap
    testing.md                     - Panduan pengujian
    deployment.md                  - Panduan deployment
    configuration.md               - Referensi konfigurasi
    database.md                    - Skema database dan seed data
  tests/
    e2e/                           - End-to-end HTTP test files
      auth.http
      products.http
      stock.http
      pos.http
      reports.http
      full-flow.http
  Pos.Core/
    Shared/
      DomainEvent.cs               - Base record untuk domain events
      IMessageBus.cs               - Interface event publishing
      IEventHandler.cs             - Interface event handling
  Pos.Infrastructure/
    Persistence/
      PosDbContext.cs              - Minimal EF Core DbContext
    MessageBus/
      InProcessMessageBus.cs       - In-process message bus implementation
  Pos.Web/
    Program.cs                     - Entry point, DI configuration
    SeedData.cs                    - Seed data initialization
    Data/
      AppDbContext.cs              - Full EF Core DbContext (9 tables)
    Pages/
      Shared/
        _Layout.cshtml             - Main layout dengan sidebar
        _LoginLayout.cshtml        - Minimal layout untuk login
      Index.cshtml(.cs)            - Dashboard
    Api/
      AuthApi.cs                   - /api/auth endpoints
      ProductApi.cs                - /api/products, /api/categories endpoints
      StockApi.cs                  - /api/stock endpoints
      TransactionApi.cs            - /api/transactions endpoints
      ReportApi.cs                 - /api/reports endpoints
    Features/
      Authentication/              - Login, logout, role management
      ProductCatalog/              - CRUD produk dan kategori
      StockManagement/             - Pelacakan inventori
      PointOfSale/                 - Keranjang, transaksi, pembayaran
      TransactionHistory/          - Riwayat transaksi, laporan
    wwwroot/
      css/
        tokens.css                 - Design tokens (oklch dark theme)
        site.css                   - Stylesheet utama
      js/
        site.js                    - Sidebar toggle + active nav
  Pos.Tests/
    Features/
      Authentication/              - Auth rules dan login handler tests
      ProductCatalog/              - Product rules dan handler tests
      StockManagement/             - Stock rules dan handler tests
      PointOfSale/                 - POS rules dan transaction handler tests
      TransactionHistory/          - Report rules dan record handler tests
```

### Struktur Feature Slice

Setiap feature mengikuti struktur internal berikut:

```
Feature/
  Core/       - Domain entities, value objects, business rules
  Port/       - Interface contracts (repositories, services)
  Adapter/    - Implementasi infrastruktur dari port interfaces
  Flow/       - Use case orchestration (commands, queries, handlers, validators, events)
  Pages/      - Razor Pages (UI layer)
  Api/        - Minimal API endpoints (jika ada)
```

Lihat [docs/architecture.md](docs/architecture.md) untuk penjelasan detail dependency rule dan data flow.

## Panduan Pengujian

### Menjalankan Semua Test

```bash
dotnet test
```

### Filter per Kategori

```bash
dotnet test --filter "Category=Authentication"
dotnet test --filter "Category=ProductCatalog"
dotnet test --filter "Category=StockManagement"
dotnet test --filter "Category=PointOfSale"
dotnet test --filter "Category=TransactionHistory"
```

### Filter per Tipe

```bash
dotnet test --filter "FullyQualifiedName~Unit"
dotnet test --filter "FullyQualifiedName~Integration"
```

### Verbose Output

```bash
dotnet test --logger "console;verbosity=detailed"
```

### E2E Tests

Menggunakan REST Client (VS Code extension) dengan file `.http` di `tests/e2e/`:

```
tests/e2e/
  auth.http           - 7 skenario autentikasi
  products.http       - 13 skenario produk
  stock.http          - 11 skenario stok
  pos.http            - 13 skenario transaksi
  reports.http        - 8 skenario laporan
  full-flow.http      - 11 langkah workflow end-to-end
```

Lihat [docs/testing.md](docs/testing.md) untuk detail lengkap test structure dan patterns.

## Dokumentasi

| Dokumen | Deskripsi |
|---------|-----------|
| [Architecture](docs/architecture.md) | Penjelasan VSA, dependency rule, event bus, data flow |
| [API Reference](docs/api.md) | Referensi endpoint lengkap dengan request/response examples |
| [Testing Guide](docs/testing.md) | Struktur test, cara menjalankan, patterns yang digunakan |
| [Deployment Guide](docs/deployment.md) | Build, publish, konfigurasi produksi |
| [Configuration](docs/configuration.md) | Referensi konfigurasi aplikasi dan environment variables |
| [Database](docs/database.md) | Skema database, ERD, seed data |

## Contributing

1. Mengikuti pola Vertical Slice Architecture
2. Letakkan kode baru di feature slice yang sesuai
3. Pastikan Core dan Port layers bebas dari dependensi infrastruktur
4. Tulis handlers sebagai pure functions dengan validasi eksplisit
5. Daftarkan service baru di `Program.cs`
6. Tulis unit test untuk business rules baru
7. Jalankan `dotnet test` sebelum submit
