# Configuration Reference

## Daftar Isi

- [Configuration Files](#configuration-files)
- [Database Configuration](#database-configuration)
- [Logging Configuration](#logging-configuration)
- [Authentication Configuration](#authentication-configuration)
- [Application URLs](#application-urls)
- [Business Rules Constants](#business-rules-constants)
- [Seed Data](#seed-data)

---

## Configuration Files

| File | Purpose | Loaded When |
|------|---------|-------------|
| `appsettings.json` | Base configuration | Always |
| `appsettings.Development.json` | Development overrides | `ASPNETCORE_ENVIRONMENT=Development` |
| `appsettings.Production.json` | Production overrides | `ASPNETCORE_ENVIRONMENT=Production` |
| `appsettings.Local.json` | Local overrides (gitignored) | Always (if exists) |

### Configuration Priority

Configuration values are resolved in this order (last wins):

1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. `appsettings.Local.json`
4. Environment variables
5. Command-line arguments

---

## Database Configuration

### SQLite Connection String

**File:** `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=pos.db"
  }
}
```

| Parameter | Description | Example |
|-----------|-------------|---------|
| `Data Source` | Database file path | `pos.db`, `/var/data/pos.db` |

### Custom Database Location

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=/var/lib/pos/pos.db"
  }
}
```

Or via environment variable:

```bash
export ConnectionStrings__DefaultConnection="Data Source=/var/lib/pos/pos.db"
```

### Database Initialization

Aplikasi menggunakan `EnsureCreated()` untuk membuat database schema secara otomatis saat pertama kali dijalankan. Seed data juga dilakukan otomatis oleh `SeedData.Initialize()`.

---

## Logging Configuration

### Default Configuration

**File:** `appsettings.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Development Configuration

**File:** `appsettings.Development.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

### Log Levels

| Level | Description |
|-------|-------------|
| `Trace` | Verbose, detailed information |
| `Debug` | Debugging information |
| `Information` | General information |
| `Warning` | Potentially problematic situations |
| `Error` | Error events |
| `Critical` | Failure situations requiring immediate attention |

### Production Configuration

Create `appsettings.Production.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Warning"
    }
  }
}
```

---

## Authentication Configuration

### Cookie Authentication

**File:** `Program.cs` (configured in code)

```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });
```

| Setting | Value | Description |
|---------|-------|-------------|
| Login Path | `/Login` | Redirect URL for unauthorized access |
| Logout Path | `/Logout` | Redirect URL after logout |
| Expiry | 8 hours | Session lifetime |

### Password Hashing

**Algorithm:** BCrypt.Net-Next

| Setting | Value |
|---------|-------|
| Algorithm | BCrypt |
| Work Factor | Default (10) |
| Version | 4.0.3 |

### User Roles

| Role | Value | Description |
|------|-------|-------------|
| `Cashier` | 0 | Basic POS operations |
| `Manager` | 1 | Reports and stock management |
| `Admin` | 2 | Full access including user management |

---

## Application URLs

### Development (launchSettings.json)

```json
{
  "profiles": {
    "Pos.Web": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:7001;http://localhost:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

| Protocol | URL | Purpose |
|----------|-----|---------|
| HTTPS | `https://localhost:7001` | Secure connection |
| HTTP | `http://localhost:5001` | Development testing |

### Production URLs

Configure via environment variable:

```bash
export ASPNETCORE_URLS="http://localhost:5000;https://localhost:5001"
```

Or in `Program.cs`:

```csharp
builder.WebHost.UseUrls("http://0.0.0.0:5000", "https://0.0.0.0:5001");
```

### Environment Variables

| Variable | Description | Default | Example |
|----------|-------------|---------|---------|
| `ASPNETCORE_ENVIRONMENT` | Environment name | `Production` | `Development` |
| `ASPNETCORE_URLS` | Listening URLs | `http://localhost:5000` | `http://0.0.0.0:5000` |
| `ASPNETCORE_https_port` | HTTPS port | `5001` | `443` |

---

## Business Rules Constants

### Authentication Rules

**File:** `Pos.Web/Features/Authentication/Core/AuthenticationRules.cs`

| Constant | Value | Description |
|----------|-------|-------------|
| `MinPasswordLength` | 6 | Minimum password characters |

### Product Rules

**File:** `Pos.Web/Features/ProductCatalog/Core/ProductRules.cs`

| Constant | Value | Description |
|----------|-------|-------------|
| SKU Format | `XXX-000` | 3 letters, dash, 3 digits |
| Max Name Length | 200 | Maximum product name characters |
| Max Price | 999999.99 | Maximum product price |
| Max Discount | 50% | Maximum discount percentage |

### Stock Rules

**File:** `Pos.Web/Features/StockManagement/Core/StockRules.cs`

| Constant | Value | Description |
|----------|-------|-------------|
| `MaxAdjustment` | 1000 | Maximum units per adjustment |
| `MinQuantity` | 0 | Minimum stock quantity |

### POS Rules

**File:** `Pos.Web/Features/PointOfSale/Core/POSRules.cs`

| Constant | Value | Description |
|----------|-------|-------------|
| `TaxRate` | 0.11 (11%) | Indonesian PPN tax rate |
| `MaxCartQuantity` | 999 | Maximum quantity per item |
| Transaction Format | `TRX-YYYYMMDD-HHMMSS-XXXXXX` | Transaction number format |

### Report Rules

**File:** `Pos.Web/Features/TransactionHistory/Core/ReportRules.cs`

| Constant | Value | Description |
|----------|-------|-------------|
| `MaxTopProducts` | 10 | Maximum top products in report |
| `DefaultPageSize` | 20 | Default items per page |

---

## Seed Data

### Users

| Username | Password | Full Name | Role |
|----------|----------|-----------|------|
| `admin` | `admin123` | Administrator | Admin |
| `cashier` | `cashier123` | Cashier User | Cashier |

### Categories

| Name | Description |
|------|-------------|
| Food | Food products |
| Beverages | Beverage products |
| Electronics | Electronic products |

### Products

| Name | SKU | Price | Category |
|------|-----|-------|----------|
| Indomie Goreng | FOD-001 | Rp 3,500 | Food |
| Indomie Rebus | FOD-002 | Rp 3,500 | Food |
| Nasi Kucing | FOD-003 | Rp 8,000 | Food |
| Roti Tawar | FOD-004 | Rp 15,000 | Food |
| Aqua 600ml | BEV-001 | Rp 4,000 | Beverages |
| Es Teh Manis | BEV-002 | Rp 5,000 | Beverages |
| Kopi Susu | BEV-003 | Rp 12,000 | Beverages |
| Jeruk Segar | BEV-004 | Rp 10,000 | Beverages |
| Charger Cable USB-C | ELC-001 | Rp 35,000 | Electronics |
| Power Bank 10000mAh | ELC-002 | Rp 125,000 | Electronics |

### Stock

| Product | Quantity | Minimum |
|---------|----------|---------|
| All products | 100 units each | 10 units |
