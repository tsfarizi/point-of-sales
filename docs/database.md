# Database Reference

## Daftar Isi

- [Overview](#overview)
- [Entity Relationship Diagram](#entity-relationship-diagram)
- [Table Schema](#table-schema)
- [Indexes](#indexes)
- [Seed Data](#seed-data)

---

## Overview

| Property | Value |
|----------|-------|
| Database Engine | SQLite |
| ORM | Entity Framework Core 8.0.0 |
| DbContext | `AppDbContext` (`Pos.Web/Data/AppDbContext.cs`) |
| Connection String | `Data Source=pos.db` |
| Initialization | `EnsureCreated()` (automatic) |
| Primary Keys | `Guid` |
| Monetary Precision | `decimal(18, 2)` |

---

## Entity Relationship Diagram

```mermaid
erDiagram
    User {
        Guid Id PK
        string Username UK
        string PasswordHash
        string FullName
        int Role
        bool IsActive
        DateTime CreatedAt
    }

    Category {
        Guid Id PK
        string Name
        string Description
    }

    Product {
        Guid Id PK
        string Name
        string Sku UK
        string Description
        decimal Price
        Guid CategoryId FK
        bool IsActive
        DateTime CreatedAt
        DateTime UpdatedAt
    }

    Stock {
        Guid Id PK
        Guid ProductId FK UK
        int Quantity
        int MinimumQuantity
        DateTime LastUpdated
    }

    StockMovement {
        Guid Id PK
        Guid StockId FK
        int Type
        int Quantity
        string Reason
        DateTime CreatedAt
    }

    Transaction {
        Guid Id PK
        string TransactionNumber UK
        Guid UserId FK
        decimal SubTotal
        decimal TaxAmount
        decimal TotalAmount
        int PaymentMethod
        decimal AmountPaid
        decimal ChangeAmount
        int Status
        DateTime CreatedAt
        DateTime CompletedAt
    }

    TransactionItem {
        Guid Id PK
        Guid TransactionId FK
        Guid ProductId
        string ProductName
        string ProductSku
        int Quantity
        decimal UnitPrice
        decimal TotalPrice
    }

    TransactionRecord {
        Guid Id PK
        Guid OriginalTransactionId
        string TransactionNumber UK
        Guid UserId
        decimal SubTotal
        decimal TaxAmount
        decimal TotalAmount
        string PaymentMethod
        decimal AmountPaid
        decimal ChangeAmount
        int ItemCount
        DateTime TransactionDate
        DateTime CreatedAt
    }

    TransactionRecordItem {
        Guid Id PK
        Guid TransactionRecordId FK
        string ProductName
        string ProductSku
        int Quantity
        decimal UnitPrice
        decimal TotalPrice
    }

    Category ||--o{ Product : "has"
    Product ||--|| Stock : "has"
    Stock ||--o{ StockMovement : "tracks"
    User ||--o{ Transaction : "creates"
    Transaction ||--o{ TransactionItem : "contains"
    Transaction ||--o| TransactionRecord : "recorded as"
    TransactionRecord ||--o{ TransactionRecordItem : "contains"
```

---

## Table Schema

### Users

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | `Guid` | PK | Unique identifier |
| `Username` | `string(100)` | UNIQUE, NOT NULL | Login username |
| `PasswordHash` | `string(200)` | NOT NULL | BCrypt hashed password |
| `FullName` | `string(200)` | NOT NULL | Display name |
| `Role` | `int` (enum) | NOT NULL | 0=Cashier, 1=Manager, 2=Admin |
| `IsActive` | `bool` | NOT NULL | Account status |
| `CreatedAt` | `DateTime` | NOT NULL | Creation timestamp |

### Categories

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | `Guid` | PK | Unique identifier |
| `Name` | `string(100)` | NOT NULL | Category name |
| `Description` | `string(500)` | | Category description |

### Products

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | `Guid` | PK | Unique identifier |
| `Name` | `string(200)` | NOT NULL | Product name |
| `Sku` | `string(10)` | UNIQUE, NOT NULL | Stock Keeping Unit (format: `XXX-000`) |
| `Description` | `string(2000)` | | Product description |
| `Price` | `decimal(18,2)` | NOT NULL | Unit price |
| `CategoryId` | `Guid` | FK → Categories | Category reference |
| `IsActive` | `bool` | NOT NULL | Soft delete flag |
| `CreatedAt` | `DateTime` | NOT NULL | Creation timestamp |
| `UpdatedAt` | `DateTime?` | | Last update timestamp |

### Stocks

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | `Guid` | PK | Unique identifier |
| `ProductId` | `Guid` | UNIQUE, FK → Products | One stock per product |
| `Quantity` | `int` | NOT NULL | Current quantity |
| `MinimumQuantity` | `int` | NOT NULL | Low stock threshold |
| `LastUpdated` | `DateTime` | NOT NULL | Last modification timestamp |

### StockMovements

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | `Guid` | PK | Unique identifier |
| `StockId` | `Guid` | FK → Stocks | Stock reference |
| `Type` | `int` (enum) | NOT NULL | 0=Adjustment, 1=Sale, 2=Return, 3=Restock |
| `Quantity` | `int` | NOT NULL | Movement quantity |
| `Reason` | `string` | NOT NULL | Movement reason |
| `CreatedAt` | `DateTime` | NOT NULL | Movement timestamp |

### Transactions

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | `Guid` | PK | Unique identifier |
| `TransactionNumber` | `string(30)` | UNIQUE, NOT NULL | Format: `TRX-YYYYMMDD-HHMMSS-XXXXXX` |
| `UserId` | `Guid` | FK → Users | Cashier reference |
| `SubTotal` | `decimal(18,2)` | NOT NULL | Sum of item prices |
| `TaxAmount` | `decimal(18,2)` | NOT NULL | Tax amount (11% PPN) |
| `TotalAmount` | `decimal(18,2)` | NOT NULL | SubTotal + TaxAmount |
| `PaymentMethod` | `int` (enum) | NOT NULL | 0=Cash, 1=CreditCard, 2=DebitCard, 3=DigitalWallet |
| `AmountPaid` | `decimal(18,2)` | NOT NULL | Amount received from customer |
| `ChangeAmount` | `decimal(18,2)` | NOT NULL | Change returned to customer |
| `Status` | `int` (enum) | NOT NULL | 0=Pending, 1=Completed, 2=Cancelled, 3=Refunded |
| `CreatedAt` | `DateTime` | NOT NULL | Transaction creation timestamp |
| `CompletedAt` | `DateTime?` | | Payment completion timestamp |

### TransactionItems

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | `Guid` | PK | Unique identifier |
| `TransactionId` | `Guid` | FK → Transactions | Transaction reference |
| `ProductId` | `Guid` | | Product reference |
| `ProductName` | `string(200)` | NOT NULL | Snapshot of product name |
| `ProductSku` | `string(10)` | NOT NULL | Snapshot of product SKU |
| `Quantity` | `int` | NOT NULL | Item quantity |
| `UnitPrice` | `decimal(18,2)` | NOT NULL | Snapshot of unit price |
| `TotalPrice` | `decimal(18,2)` | NOT NULL | UnitPrice × Quantity |

### TransactionRecords

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | `Guid` | PK | Unique identifier |
| `OriginalTransactionId` | `Guid` | | Reference to original Transaction |
| `TransactionNumber` | `string(30)` | UNIQUE, NOT NULL | Transaction number |
| `UserId` | `Guid` | | Cashier reference |
| `SubTotal` | `decimal(18,2)` | NOT NULL | Sum of item prices |
| `TaxAmount` | `decimal(18,2)` | NOT NULL | Tax amount |
| `TotalAmount` | `decimal(18,2)` | NOT NULL | Total amount |
| `PaymentMethod` | `string(50)` | NOT NULL | Payment method as string |
| `AmountPaid` | `decimal(18,2)` | NOT NULL | Amount received |
| `ChangeAmount` | `decimal(18,2)` | NOT NULL | Change returned |
| `ItemCount` | `int` | NOT NULL | Total number of items |
| `TransactionDate` | `DateTime` | NOT NULL | Transaction completion date |
| `CreatedAt` | `DateTime` | NOT NULL | Record creation timestamp |

### TransactionRecordItems

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | `Guid` | PK | Unique identifier |
| `TransactionRecordId` | `Guid` | FK → TransactionRecords | Record reference |
| `ProductName` | `string(200)` | NOT NULL | Product name |
| `ProductSku` | `string(10)` | NOT NULL | Product SKU |
| `Quantity` | `int` | NOT NULL | Item quantity |
| `UnitPrice` | `decimal(18,2)` | NOT NULL | Unit price |
| `TotalPrice` | `decimal(18,2)` | NOT NULL | Total price |

---

## Indexes

| Table | Column(s) | Type | Description |
|-------|-----------|------|-------------|
| Users | Username | UNIQUE | Fast lookup by username |
| Products | Sku | UNIQUE | Fast lookup by SKU |
| Stocks | ProductId | UNIQUE | One stock per product |
| Transactions | TransactionNumber | UNIQUE | Fast lookup by transaction number |
| TransactionRecords | TransactionNumber | UNIQUE | Fast lookup by record number |

---

## Seed Data

### Users

```csharp
// admin
new User
{
    Id = Guid.NewGuid(),
    Username = "admin",
    PasswordHash = BCrypt.HashPassword("admin123"),
    FullName = "Administrator",
    Role = UserRole.Admin,
    IsActive = true,
    CreatedAt = DateTime.UtcNow
}

// cashier
new User
{
    Id = Guid.NewGuid(),
    Username = "cashier",
    PasswordHash = BCrypt.HashPassword("cashier123"),
    FullName = "Cashier User",
    Role = UserRole.Cashier,
    IsActive = true,
    CreatedAt = DateTime.UtcNow
}
```

### Categories

```csharp
new Category { Id = Guid.NewGuid(), Name = "Food", Description = "Food products" }
new Category { Id = Guid.NewGuid(), Name = "Beverages", Description = "Beverage products" }
new Category { Id = Guid.NewGuid(), Name = "Electronics", Description = "Electronic products" }
```

### Products

| Name | SKU | Price (Rp) | Category |
|------|-----|-----------|----------|
| Indomie Goreng | FOD-001 | 3,500 | Food |
| Indomie Rebus | FOD-002 | 3,500 | Food |
| Nasi Kucing | FOD-003 | 8,000 | Food |
| Roti Tawar | FOD-004 | 15,000 | Food |
| Aqua 600ml | BEV-001 | 4,000 | Beverages |
| Es Teh Manis | BEV-002 | 5,000 | Beverages |
| Kopi Susu | BEV-003 | 12,000 | Beverages |
| Jeruk Segar | BEV-004 | 10,000 | Beverages |
| Charger Cable USB-C | ELC-001 | 35,000 | Electronics |
| Power Bank 10000mAh | ELC-002 | 125,000 | Electronics |

### Stock

All products initialized with:
- `Quantity`: 100 units
- `MinimumQuantity`: 10 units
