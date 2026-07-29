# Testing Guide

## Daftar Isi

- [Test Framework](#test-framework)
- [Test Structure](#test-structure)
- [Unit Tests](#unit-tests)
- [Integration Tests](#integration-tests)
- [Running Tests](#running-tests)
- [E2E Tests](#e2e-tests)
- [Test Patterns](#test-patterns)
- [Adding New Tests](#adding-new-tests)

---

## Test Framework

| Package | Version | Purpose |
|---------|---------|---------|
| xUnit | 2.6.2 | Test framework |
| Moq | 4.20.70 | Mocking framework |
| Microsoft.EntityFrameworkCore.InMemory | 8.0.0 | In-memory database untuk integration tests |
| Microsoft.NET.Test.Sdk | 17.8.0 | Test runner |

---

## Test Structure

Tests mengikuti struktur feature slice:

```
Pos.Tests/
  Features/
    Authentication/
      Unit/
        AuthenticationRulesTests.cs         - 12 tests
      Integration/
        LoginHandlerTests.cs                - 7 tests
    ProductCatalog/
      Unit/
        ProductRulesTests.cs                - 10 tests
      Integration/
        ProductHandlerTests.cs              - 5 tests
    StockManagement/
      Unit/
        StockRulesTests.cs                  - 18 tests
      Integration/
        StockHandlerTests.cs                - 6 tests
    PointOfSale/
      Unit/
        POSRulesTests.cs                    - 18 tests
      Integration/
        TransactionHandlerTests.cs          - 10 tests
    TransactionHistory/
      Unit/
        ReportRulesTests.cs                 - 14 tests
      Integration/
        TransactionRecordHandlerTests.cs    - 8 tests
```

### Test Count Summary

| Feature | Unit | Integration | Total |
|---------|------|-------------|-------|
| Authentication | 12 | 7 | 19 |
| ProductCatalog | 10 | 5 | 15 |
| StockManagement | 18 | 6 | 24 |
| PointOfSale | 18 | 10 | 28 |
| TransactionHistory | 14 | 8 | 22 |
| **Total** | **72** | **36** | **108** |

---

## Unit Tests

Unit tests memvalidasi pure business rules **tanpa dependensi infrastruktur**.

### Coverage

#### Authentication Rules (12 tests)
- Password length validation (min 6 characters)
- Username format validation
- Role enum values

#### Product Rules (10 tests)
- SKU format validation (`XXX-000` pattern: 3 letters, dash, 3 digits)
- Price validation (positive, max 2 decimal places)
- Product name validation (non-empty, max 200 characters)
- Discount calculation

#### Stock Rules (18 tests)
- Minimum quantity validation
- Stock adjustment boundaries (+/-1000 max)
- Non-negative stock validation
- Movement type validation

#### POS Rules (18 tests)
- Subtotal calculation
- Tax calculation (11% PPN)
- Change calculation
- Transaction number format (`TRX-YYYYMMDD-HHMMSS-XXXXXX`)
- Cart quantity limits (max 999)
- Payment method validation

#### Report Rules (14 tests)
- Daily sales calculation
- Average transaction value
- Top products ranking
- Payment method breakdown

### Example: ProductRulesTests

```csharp
[Theory]
[InlineData("ABC-123", true)]
[InlineData("AB-123", false)]    // Too short prefix
[InlineData("ABCDEF-123", false)] // Too long prefix
[InlineData("ABC-1", false)]     // Too short suffix
[InlineData("ABC-1234", false)]  // Too long suffix
[InlineData("abc-123", false)]   // Lowercase
[InlineData("123-456", false)]   // Numbers in prefix
public void IsValidSku_ValidatesFormat(string sku, bool expected)
{
    var result = ProductRules.IsValidSku(sku);
    Assert.Equal(expected, result);
}
```

### Example: POSRulesTests

```csharp
[Theory]
[InlineData(100000, 7770, 110000, 12100)]  // Valid change
[InlineData(100000, 7770, 7770, 0)]       // Exact payment
[InlineData(100000, 7770, 5000, -1)]      // Insufficient (returns -1)
public void CalculateChange_ReturnsCorrectAmount(
    decimal subtotal, decimal tax, decimal amountPaid, decimal expectedChange)
{
    var total = POSRules.CalculateTotal(subtotal, tax);
    var change = POSRules.CalculateChange(total, amountPaid);
    Assert.Equal(expectedChange, change);
}
```

---

## Integration Tests

Integration tests memvalidasi handler behavior dengan **mocked dependencies**.

### Coverage

#### Login Handler (7 tests)
- Login success
- Login with wrong password
- Login with non-existent user
- Login with inactive user
- Login with empty credentials
- Event published on success
- No event published on failure

#### Product Handler (5 tests)
- Create product success
- Create product with duplicate SKU
- Update product success
- Get products with search filter
- Get products with category filter

#### Stock Handler (6 tests)
- Adjust stock success (restock)
- Adjust stock success (sale)
- Adjust stock with insufficient quantity
- Adjust stock to below minimum
- Get stock history
- Low stock filter

#### Transaction Handler (10 tests)
- Create transaction
- Add item to cart
- Add item with insufficient stock
- Remove item from cart
- Remove non-existent item
- Complete transaction
- Complete with insufficient payment
- Get cart details
- Event published on completion
- Transaction record created via event

#### Transaction Record Handler (8 tests)
- Handle transaction completed event
- Get transactions with date filter
- Get transactions with search
- Get transactions with pagination
- Get transaction detail
- Get daily report
- Get daily report with no transactions
- Report calculation accuracy

### Example: LoginHandlerTests

```csharp
[Fact]
public async Task HandleAsync_ValidCredentials_ReturnsUser()
{
    // Arrange
    var user = new User
    {
        Id = Guid.NewGuid(),
        Username = "admin",
        IsActive = true,
        Role = UserRole.Admin
    };

    _userRepositoryMock
        .Setup(r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>()))
        .ReturnsAsync(user);

    _passwordHasherMock
        .Setup(h => h.VerifyPassword("admin123", It.IsAny<string>()))
        .Returns(true);

    // Act
    var result = await _handler.HandleAsync(new LoginCommand("admin", "admin123"));

    // Assert
    Assert.NotNull(result);
    Assert.Equal("admin", result.Username);
    Assert.Equal(UserRole.Admin, result.Role);

    _userRepositoryMock.Verify(
        r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>()),
        Times.Once);
}

[Fact]
public async Task HandleAsync_WrongPassword_ReturnsNull()
{
    // Arrange
    _userRepositoryMock
        .Setup(r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>()))
        .ReturnsAsync(new User { Username = "admin", IsActive = true });

    _passwordHasherMock
        .Setup(h => h.VerifyPassword("wrongpassword", It.IsAny<string>()))
        .Returns(false);

    // Act
    var result = await _handler.HandleAsync(new LoginCommand("admin", "wrongpassword"));

    // Assert
    Assert.Null(result);

    _userRepositoryMock.Verify(
        r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>()),
        Times.Once);
}
```

### Example: TransactionHandlerTests

```csharp
[Fact]
public async Task HandleAsync_AddToCart_IncreasesQuantity()
{
    // Arrange
    var transaction = new Transaction
    {
        Id = Guid.NewGuid(),
        Status = TransactionStatus.Pending,
        Items = new List<TransactionItem>
        {
            new TransactionItem
            {
                ProductId = _productId,
                Quantity = 1,
                UnitPrice = 3500
            }
        }
    };

    var stock = new Stock
    {
        ProductId = _productId,
        Quantity = 100
    };

    _transactionRepositoryMock
        .Setup(r => r.GetByIdAsync(transaction.Id, It.IsAny<CancellationToken>()))
        .ReturnsAsync(transaction);

    _stockRepositoryMock
        .Setup(r => r.GetByProductIdAsync(_productId, It.IsAny<CancellationToken>()))
        .ReturnsAsync(stock);

    // Act
    var result = await _handler.HandleAsync(
        new AddToCartCommand(transaction.Id, _productId, 2));

    // Assert
    Assert.NotNull(result);
    Assert.Equal(3, result.Items.First(i => i.ProductId == _productId).Quantity);

    _stockRepositoryMock.Verify(
        r => r.UpdateAsync(It.IsAny<Stock>(), It.IsAny<CancellationToken>()),
        Times.Once);
}
```

---

## Running Tests

### Semua Tests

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

### Generate Coverage Report

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
```

### Run Specific Test

```bash
dotnet test --filter "FullyQualifiedName=Pos.Tests.Features.Authentication.Unit.AuthenticationRulesTests.IsValidSku_ValidatesFormat"
```

---

## E2E Tests

Menggunakan REST Client (VS Code extension) dengan file `.http` di `tests/e2e/`.

### File Structure

| File | Scenarios | Coverage |
|------|-----------|----------|
| `auth.http` | 7 | Login, logout, me endpoint |
| `products.http` | 13 | CRUD, search, filter, validation |
| `stock.http` | 11 | Adjust, history, low stock filter |
| `pos.http` | 13 | Cart lifecycle, payment |
| `reports.http` | 8 | Daily report, transaction history |
| `full-flow.http` | 11 | Complete end-to-end workflow |

### Menjalankan

1. Install REST Client extension di VS Code
2. Jalankan aplikasi: `dotnet run --project Pos.Web`
3. Buka file `.http` dan klik "Send Request" pada setiap skenario

### Contoh Skenario (full-flow.http)

```http
### 1. Login as admin
POST http://localhost:5001/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}

### 2. Create Transaction
POST http://localhost:5001/api/transactions
Content-Type: application/json

{
  "userId": "{{userId}}"
}

### 3. Add Items to Cart
POST http://localhost:5001/api/transactions/{{transactionId}}/items
Content-Type: application/json

{
  "productId": "{{productId}}",
  "quantity": 2
}

### 4. Complete Payment
POST http://localhost:5001/api/transactions/{{transactionId}}/complete
Content-Type: application/json

{
  "paymentMethod": "Cash",
  "amountPaid": 120000
}
```

---

## Test Patterns

### Arrange-Act-Assert (AAA)

Semua tests mengikuti pola AAA:

1. **Arrange**: Setup mocks, buat test data
2. **Act**: Execute handler
3. **Assert**: Verifikasi results dan mock interactions

### Mock Verification

```csharp
// Verifikasi bahwa method dipanggil tepat sekali
_repositoryMock.Verify(
    r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
    Times.Once);

// Verifikasi bahwa method tidak dipanggil
_repositoryMock.Verify(
    r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
    Times.Never);
```

### Null Return Convention

Handlers mengembalikan `null` untuk setiap validation failure atau not-found condition. Tests memverifikasi:
- Return value adalah `null`
- Tidak ada side effects (tidak ada database writes, tidak ada event published)

### InMemory Database

Integration tests menggunakan EF Core InMemory provider:

```csharp
public class ProductHandlerTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly EfProductRepository _repository;
    private readonly CreateProductHandler _handler;

    public ProductHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repository = new EfProductRepository(_context);
        _handler = new CreateProductHandler(_repository);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
```

---

## Adding New Tests

### Checklist

1. [ ] Buat test file di direktori feature/category yang sesuai
2. [ ] Gunakan naming convention: `MethodName_Scenario_ExpectedResult`
3. [ ] Gunakan `[Fact]` untuk single cases, `[Theory]` dengan `[InlineData]` untuk parameterized tests
4. [ ] Mock semua Port interfaces; jangan gunakan real databases (kecuali integration test)
5. [ ] Verifikasi return values DAN mock interactions
6. [ ] Implementasi `IDisposable` untuk InMemory database cleanup
7. [ ] Jalankan `dotnet test` untuk memastikan semua tests pass

### Naming Convention

```csharp
// Unit Test
[Fact]
public void IsValidSku_InvalidFormat_ReturnsFalse() { }

// Theory Test
[Theory]
[InlineData("ABC-123", true)]
[InlineData("AB-123", false)]
public void IsValidSku_VariousFormats_ReturnsExpected(string sku, bool expected) { }

// Integration Test
[Fact]
public async Task HandleAsync_ValidInput_ReturnsSuccess() { }
```

### File Organization

```
Pos.Tests/
  Features/
    NewFeature/
      Unit/
        NewFeatureRulesTests.cs
      Integration/
        NewFeatureHandlerTests.cs
```
