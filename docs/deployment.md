# Deployment Guide

## Daftar Isi

- [Prerequisites](#prerequisites)
- [Build](#build)
- [Publish](#publish)
- [Database Setup](#database-setup)
- [Configuration](#configuration)
- [Running in Production](#running-in-production)
- [HTTPS Configuration](#https-configuration)
- [Logging](#logging)
- [Health Checks](#health-checks)
- [Backup](#backup)
- [Troubleshooting](#troubleshooting)

---

## Prerequisites

| Requirement | Version | Notes |
|------------|---------|-------|
| .NET 8 SDK | 8.0+ | [Download](https://dotnet.microsoft.com/download/dotnet/8.0) |
| SQLite | (included) | Bundled dengan EF Core, tidak perlu install terpisah |
| OS | Windows, Linux, macOS | Cross-platform |

---

## Build

```bash
dotnet build
```

Build Debug (default):
```bash
dotnet build Pos.sln
```

Build Release:
```bash
dotnet build Pos.sln -c Release
```

---

## Publish

### Self-Contained Deployment (Windows)

Membuat executable yang berdiri sendiri tanpa perlu .NET runtime terinstall:

```bash
dotnet publish Pos.Web -c Release -r win-x64 --self-contained -o ./publish
```

Output: `./publish/Pos.Web.exe`

### Self-Contained Deployment (Linux)

```bash
dotnet publish Pos.Web -c Release -r linux-x64 --self-contained -o ./publish
```

Output: `./publish/Pos.Web`

### Framework-Dependent Deployment

Membutuhkan .NET 8 runtime terinstall di server:

```bash
dotnet publish Pos.Web -c Release -o ./publish
```

Output: `./publish/Pos.Web.dll`

### Publish dengan trimming (lebih kecil)

```bash
dotnet publish Pos.Web -c Release -r win-x64 --self-contained -p:PublishTrimmed=true -o ./publish
```

---

## Database Setup

Aplikasi menggunakan SQLite via Entity Framework Core.

### Connection String

Default connection string di `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=pos.db"
  }
}
```

Database file (`pos.db`) akan dibuat secara otomatis saat aplikasi pertama kali dijalankan.

### Seed Data

Seed data dilakukan otomatis oleh `SeedData.Initialize()` saat startup. Data yang di-seed:

| Type | Data |
|------|------|
| Users | admin (Admin), cashier (Cashier) |
| Categories | Food, Beverages, Electronics |
| Products | 10 produk (Indomie Goreng, Aqua 600ml, dll) |
| Stock | 100 unit per produk (minimum 10) |

Lihat [database.md](database.md) untuk detail lengkap.

### Using EF Core Migrations (Optional)

Jika ingin menggunakan migrations instead of `EnsureCreated()`:

```bash
# Install EF Core tools
dotnet tool install --global dotnet-ef

# Create initial migration
dotnet ef migrations add InitialCreate --project Pos.Web --startup-project Pos.Web

# Apply migration
dotnet ef database update --project Pos.Web --startup-project Pos.Web
```

**Note:** Aplikasi saat ini menggunakan `EnsureCreated()` yang otomatis membuat database schema. Migrations diperlukan jika ingin mengubah schema di produksi tanpa kehilangan data.

---

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=pos.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Environment name | `Production` |
| `ASPNETCORE_URLS` | Listening URLs | `http://localhost:5000` |
| `ASPNETCORE_https_port` | HTTPS port | `5001` |

### Environment-Specific Configuration

| File | Purpose |
|------|---------|
| `appsettings.json` | Base configuration |
| `appsettings.Development.json` | Development overrides |
| `appsettings.Production.json` | Production overrides (create manually) |

Lihat [configuration.md](configuration.md) untuk referensi lengkap.

---

## Running in Production

### Self-Contained (Windows)

```bash
dotnet publish Pos.Web -c Release -r win-x64 --self-contained -o ./publish
./publish/Pos.Web.exe
```

### Self-Contained (Linux)

```bash
dotnet publish Pos.Web -c Release -r linux-x64 --self-contained -o ./publish
chmod +x ./publish/Pos.Web
./publish/Pos.Web
```

### Framework-Dependent

```bash
dotnet publish Pos.Web -c Release -o ./publish
dotnet ./publish/Pos.Web.dll
```

### As a Windows Service

```bash
# Create service
sc create POS binPath="C:\path\to\publish\Pos.Web.exe"

# Start service
sc start POS

# Stop service
sc stop POS

# Delete service
sc delete POS
```

### As a Linux Daemon (systemd)

Create `/etc/systemd/system/pos.service`:

```ini
[Unit]
Description=POS System
After=network.target

[Service]
WorkingDirectory=/path/to/publish
ExecStart=/usr/bin/dotnet /path/to/publish/Pos.Web.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=pos
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000

[Install]
WantedBy=multi-user.target
```

Enable and start:

```bash
sudo systemctl daemon-reload
sudo systemctl enable pos
sudo systemctl start pos
```

Check status:

```bash
sudo systemctl status pos
sudo journalctl -u pos -f
```

### As a Docker Container (Optional)

Create `Dockerfile`:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Pos.Web/Pos.Web.csproj", "Pos.Web/"]
COPY ["Pos.Core/Pos.Core.csproj", "Pos.Core/"]
COPY ["Pos.Infrastructure/Pos.Infrastructure.csproj", "Pos.Infrastructure/"]
RUN dotnet restore "Pos.Web/Pos.Web.csproj"
COPY . .
WORKDIR "/src/Pos.Web"
RUN dotnet build "Pos.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Pos.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Pos.Web.dll"]
```

Build and run:

```bash
docker build -t pos-system .
docker run -d -p 5000:80 --name pos pos-system
```

---

## HTTPS Configuration

### Development

```bash
dotnet dev-certs https --trust
```

### Production

Untuk production, gunakan reverse proxy (Nginx, Caddy) atau configure certificate langsung:

#### Using Nginx Reverse Proxy

```nginx
server {
    listen 443 ssl;
    server_name pos.yourdomain.com;

    ssl_certificate /path/to/certificate.crt;
    ssl_certificate_key /path/to/private.key;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

#### Adding HTTPS to Program.cs

```csharp
// Add after builder.Build()
app.UseHttpsRedirection();
```

---

## Logging

### Default Configuration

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

### Production Logging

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

### Structured Logging (Optional)

Untuk production, pertimbangkan menggunakan structured logging provider:

```csharp
builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss";
    options.JsonWriterOptions = new JsonWriterOptions { Indented = true };
});
```

---

## Health Checks

Tambahkan health check middleware di `Program.cs`:

```csharp
// Add services
builder.Services.AddHealthChecks();

// Add endpoint
app.MapHealthChecks("/health");
```

### Custom Health Check

```csharp
builder.Services.AddHealthChecks()
    .AddSqlite(
        connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
        name: "database",
        failureStatus: HealthStatus.Degraded);
```

---

## Backup

### SQLite Database

Backup file `pos.db` secara regular:

```bash
# Linux/macOS
cp pos.db pos_backup_$(date +%Y%m%d).db

# Windows (PowerShell)
Copy-Item pos.db "pos_backup_$(Get-Date -Format yyyyMMdd).db"
```

### Automated Backup Script (Linux)

Create `/usr/local/bin/pos-backup.sh`:

```bash
#!/bin/bash
BACKUP_DIR="/backups/pos"
DB_PATH="/path/to/app/pos.db"
TIMESTAMP=$(date +%Y%m%d_%H%M%S)

mkdir -p $BACKUP_DIR
cp $DB_PATH "$BACKUP_DIR/pos_$TIMESTAMP.db"

# Keep only last 30 backups
find $BACKUP_DIR -name "pos_*.db" -mtime +30 -delete
```

Cron job (daily at 2 AM):

```bash
0 2 * * * /usr/local/bin/pos-backup.sh
```

---

## Troubleshooting

### Common Issues

| Issue | Solution |
|-------|----------|
| `Port already in use` | Change port in `launchSettings.json` or `ASPNETCORE_URLS` |
| `Database locked` | Ensure only one instance accessing `pos.db` |
| `Permission denied` (Linux) | Run with `sudo` or set proper file permissions |
| `Certificate not trusted` | Run `dotnet dev-certs https --trust` |
| `Seed data not created` | Check if `pos.db` already exists; delete and restart |

### Logs

Check application logs:

```bash
# Linux (systemd)
sudo journalctl -u pos -f

# Windows (Event Viewer)
Get-EventLog -LogName Application -Source "Pos.Web"
```

### Reset Database

Delete `pos.db` and restart application:

```bash
rm pos.db
dotnet run --project Pos.Web
```
