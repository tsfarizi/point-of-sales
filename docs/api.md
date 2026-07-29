# API Reference

## Daftar Isi

- [Overview](#overview)
- [Authentication](#authentication)
- [Products](#products)
- [Categories](#categories)
- [Stock](#stock)
- [Transactions](#transactions)
- [Reports](#reports)
- [Razor Pages Routes](#razor-pages-routes)
- [Error Handling](#error-handling)
- [Status Codes](#status-codes)

---

## Overview

Aplikasi mengekspos dua jenis interface:

| Type | Base Path | Content Type | Use Case |
|------|-----------|-------------|----------|
| REST API | `/api/*` | JSON | Programmatic access, integrasi |
| Razor Pages | `/*` | HTML | Browser-based UI |

### Base URL

```
https://localhost:7001   (HTTPS - Development)
http://localhost:5001    (HTTP - Development)
```

### Content Type

Semua API endpoints menerima dan mengembalikan `application/json`.

---

## Authentication

Aplikasi menggunakan cookie-based authentication. Setelah login, session cookie di-set dan dikirim otomatis oleh browser pada request berikutnya.

| Method | Path | Description | Auth |
|--------|------|-------------|------|
| `POST` | `/api/auth/login` | Authenticate user | No |
| `POST` | `/api/auth/logout` | Sign out | Yes |
| `GET` | `/api/auth/me` | Get current user info | Yes |

### POST /api/auth/login

Authenticate user dan set session cookie.

**Request:**
```json
{
  "username": "admin",
  "password": "admin123"
}
```

**Response (200):**
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "username": "admin",
  "fullName": "Administrator",
  "role": "Admin"
}
```

**Response (401):**
```json
{
  "error": "Invalid username or password"
}
```

**Notes:**
- Cookie expiry: 8 jam (dikonfigurasi di `Program.cs`)
- Login path redirect: `/Login`

### POST /api/auth/logout

Sign out dan hapus session cookie.

**Response (200):**
```json
{
  "message": "Logged out successfully"
}
```

### GET /api/auth/me

Get informasi user yang sedang login.

**Response (200):**
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "username": "admin",
  "fullName": "Administrator",
  "role": "Admin"
}
```

**Response (401):**
```json
{
  "error": "Not authenticated"
}
```

---

## Products

| Method | Path | Description | Auth |
|--------|------|-------------|------|
| `GET` | `/api/products` | List products | No |
| `GET` | `/api/products/{id}` | Get product by ID | No |
| `POST` | `/api/products` | Create product | No |
| `PUT` | `/api/products/{id}` | Update product | No |
| `DELETE` | `/api/products/{id}` | Deactivate product | No |

### GET /api/products

List semua produk dengan optional search dan category filter.

**Query Parameters:**

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `search` | string | No | Filter by name (case-insensitive contains) |
| `categoryId` | guid | No | Filter by category ID |

**Response (200):**
```json
[
  {
    "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "name": "Indomie Goreng",
    "sku": "FOD-001",
    "description": "Instant noodle goreng",
    "price": 3500.00,
    "categoryId": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
    "category": {
      "id": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
      "name": "Food"
    },
    "isActive": true,
    "createdAt": "2025-01-15T00:00:00Z",
    "updatedAt": null
  }
]
```

### GET /api/products/{id}

Get detail satu produk.

**Response (200):**
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "name": "Indomie Goreng",
  "sku": "FOD-001",
  "description": "Instant noodle goreng",
  "price": 3500.00,
  "categoryId": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "category": {
    "id": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
    "name": "Food"
  },
  "isActive": true,
  "createdAt": "2025-01-15T00:00:00Z",
  "updatedAt": null
}
```

**Response (404):**
```json
{
  "error": "Product not found"
}
```

### POST /api/products

Create produk baru.

**Request:**
```json
{
  "name": "Indomie Goreng",
  "sku": "FOD-001",
  "description": "Instant noodle goreng",
  "price": 3500.00,
  "categoryId": "b2c3d4e5-f6a7-8901-bcde-f12345678901"
}
```

**Validation Rules:**
- `name`: Required, max 200 characters
- `sku`: Required, format `XXX-000` (3 letters, dash, 3 digits), unique
- `price`: Required, > 0, max 2 decimal places
- `categoryId`: Required, must exist

**Response (201):** Created product object

**Response (400):**
```json
{
  "error": "Validation failed: SKU already exists"
}
```

### PUT /api/products/{id}

Update produk yang sudah ada.

**Request:**
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "name": "Indomie Goreng Update",
  "sku": "FOD-001",
  "description": "Updated description",
  "price": 4000.00,
  "categoryId": "b2c3d4e5-f6a7-8901-bcde-f12345678901"
}
```

**Validation Rules:**
- `id` di request body harus sama dengan `id` di URL
- `sku` harus unique (kecuali tetap sama dengan produk yang diupdate)

**Response (200):** Updated product object

**Response (400):** Validation error

**Response (404):** Product not found

### DELETE /api/products/{id}

Soft delete produk (set `isActive = false`).

**Response (200):**
```json
{
  "message": "Product deactivated.",
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
}
```

**Response (404):**
```json
{
  "error": "Product not found"
}
```

---

## Categories

| Method | Path | Description | Auth |
|--------|------|-------------|------|
| `GET` | `/api/categories` | List all categories | No |

### GET /api/categories

List semua kategori.

**Response (200):**
```json
[
  {
    "id": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
    "name": "Food",
    "description": "Food products"
  },
  {
    "id": "c3d4e5f6-a7b8-9012-cdef-123456789012",
    "name": "Beverages",
    "description": "Beverage products"
  },
  {
    "id": "d4e5f6a7-b8c9-0123-defa-234567890123",
    "name": "Electronics",
    "description": "Electronic products"
  }
]
```

---

## Stock

| Method | Path | Description | Auth |
|--------|------|-------------|------|
| `GET` | `/api/stock` | List stock levels | No |
| `GET` | `/api/stock/{id}` | Get stock by ID | No |
| `POST` | `/api/stock/adjust` | Adjust stock quantity | No |
| `GET` | `/api/stock/{id}/history` | Get stock movement history | No |

### GET /api/stock

List semua stock levels.

**Query Parameters:**

| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| `lowStockOnly` | bool | No | false | Hanya tampilkan stock di bawah minimum |

**Response (200):**
```json
[
  {
    "id": "e5f6a7b8-c9d0-1234-efab-345678901234",
    "productId": "a1b2c3d4-e5f67890-abcd-ef1234567890",
    "quantity": 100,
    "minimumQuantity": 10,
    "lastUpdated": "2025-01-15T00:00:00Z"
  }
]
```

### GET /api/stock/{id}

Get detail satu stock.

**Response (200):** Stock object

**Response (404):** Stock not found

### POST /api/stock/adjust

Penyesuaian stok (restock, adjustment, return, dll).

**Request:**
```json
{
  "stockId": "e5f6a7b8-c9d0-1234-efab-345678901234",
  "type": "Restock",
  "quantity": 50,
  "reason": "New shipment received"
}
```

**Movement Types:**

| Type | Deskripsi |
|------|-----------|
| `Adjustment` | Manual adjustment ( bisa +/- ) |
| `Sale` | Pengurangan karena penjualan |
| `Return` | Penambahan karena return |
| `Restock` | Penambahan karena restock |

**Validation Rules:**
- `quantity`: Must be > 0
- `quantity` untuk Adjustment: max +/-1000
- Stock tidak boleh negative setelah adjustment

**Response (200):** Updated stock object

**Response (400):**
```json
{
  "error": "Validation failed: Stock cannot be negative"
}
```

### GET /api/stock/{id}/history

Get riwayat pergerakan stok.

**Response (200):**
```json
[
  {
    "id": "f6a7b8c9-d0e1-2345-fabc-456789012345",
    "stockId": "e5f6a7b8-c9d0-1234-efab-345678901234",
    "type": "Restock",
    "quantity": 50,
    "reason": "New shipment received",
    "createdAt": "2025-01-15T10:30:00Z"
  }
]
```

---

## Transactions

| Method | Path | Description | Auth |
|--------|------|-------------|------|
| `POST` | `/api/transactions` | Create new transaction (cart) | No |
| `GET` | `/api/transactions/{id}` | Get transaction with items | No |
| `POST` | `/api/transactions/{id}/items` | Add item to cart | No |
| `DELETE` | `/api/transactions/{id}/items/{productId}` | Remove item from cart | No |
| `POST` | `/api/transactions/{id}/complete` | Complete payment | No |

### POST /api/transactions

Buat transaksi baru (keranjang kosong).

**Request:**
```json
{
  "userId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
}
```

**Response (201):**
```json
{
  "id": "12345678-abcd-ef01-2345-678901234567",
  "transactionNumber": "TRX-20250115-103045-A1B2C3",
  "userId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "subTotal": 0,
  "taxAmount": 0,
  "totalAmount": 0,
  "status": "Pending",
  "items": [],
  "createdAt": "2025-01-15T10:30:45Z"
}
```

### GET /api/transactions/{id}

Get detail transaksi dengan items.

**Response (200):**
```json
{
  "id": "12345678-abcd-ef01-2345-678901234567",
  "transactionNumber": "TRX-20250115-103045-A1B2C3",
  "userId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "subTotal": 7000.00,
  "taxAmount": 770.00,
  "totalAmount": 7770.00,
  "status": "Pending",
  "items": [
    {
      "id": "item-guid",
      "productId": "product-guid",
      "productName": "Indomie Goreng",
      "productSku": "FOD-001",
      "quantity": 2,
      "unitPrice": 3500.00,
      "totalPrice": 7000.00
    }
  ],
  "createdAt": "2025-01-15T10:30:45Z"
}
```

### POST /api/transactions/{id}/items

Tambah item ke keranjang.

**Request:**
```json
{
  "productId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "quantity": 2
}
```

**Validation Rules:**
- Product harus exist dan active
- Stock harus mencukupi
- Quantity max 999 per item
- Product tidak boleh duplikat (update quantity jika sudah ada)

**Response (200):** Updated transaction object

**Response (400):**
```json
{
  "error": "Insufficient stock. Available: 5, Requested: 10"
}
```

### DELETE /api/transactions/{id}/items/{productId}

Hapus item dari keranjang.

**Response (200):** Updated transaction object

**Response (400):**
```json
{
  "error": "Item not found in cart"
}
```

### POST /api/transactions/{id}/complete

Selesaikan pembayaran.

**Request:**
```json
{
  "paymentMethod": "Cash",
  "amountPaid": 120000.00
}
```

**Payment Methods:**

| Method | Deskripsi |
|--------|-----------|
| `Cash` | Tunai |
| `CreditCard` | Kartu kredit |
| `DebitCard` | Kartu debit |
| `DigitalWallet` | Dompet digital |

**Validation Rules:**
- Transaction harus memiliki minimal 1 item
- `amountPaid` harus >= `totalAmount` (untuk Cash)
- `changeAmount` = `amountPaid` - `totalAmount`

**Response (200):**
```json
{
  "id": "12345678-abcd-ef01-2345-678901234567",
  "transactionNumber": "TRX-20250115-103045-A1B2C3",
  "totalAmount": 7770.00,
  "paymentMethod": "Cash",
  "amountPaid": 120000.00,
  "changeAmount": 42230.00,
  "status": "Completed",
  "completedAt": "2025-01-15T10:35:00Z"
}
```

**Response (400):**
```json
{
  "error": "Insufficient payment. Total: 7770, Paid: 5000"
}
```

**Side Effects:**
- Stock berkurang sesuai quantity
- `TransactionCompletedEvent` dipublish (membuat TransactionRecord)

---

## Reports

| Method | Path | Description | Auth |
|--------|------|-------------|------|
| `GET` | `/api/reports/daily` | Daily sales report | No |
| `GET` | `/api/reports/transactions` | Transaction history | No |

### GET /api/reports/daily

Laporan penjualan harian.

**Query Parameters:**

| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| `date` | ISO 8601 | No | today | Tanggal laporan |

**Response (200):**
```json
{
  "date": "2025-01-15T00:00:00",
  "totalSales": 300000.00,
  "totalTransactions": 5,
  "averageTransactionValue": 60000.00,
  "topProducts": [
    { "productName": "Indomie Goreng", "quantity": 10 },
    { "productName": "Aqua 600ml", "quantity": 8 }
  ],
  "paymentMethodBreakdown": {
    "Cash": 200000.00,
    "CreditCard": 100000.00
  }
}
```

### GET /api/reports/transactions

Riwayat transaksi dengan pagination.

**Query Parameters:**

| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| `startDate` | ISO 8601 | No | (all) | Filter dari tanggal |
| `endDate` | ISO 8601 | No | (all) | Filter sampai tanggal |
| `search` | string | No | (empty) | Filter by transaction number |
| `page` | int | No | 1 | Halaman saat ini |
| `pageSize` | int | No | 20 | Jumlah item per halaman |

**Response (200):**
```json
{
  "records": [
    {
      "id": "record-guid",
      "transactionNumber": "TRX-20250115-103045-A1B2C3",
      "userId": "user-guid",
      "subTotal": 7000.00,
      "taxAmount": 770.00,
      "totalAmount": 7770.00,
      "paymentMethod": "Cash",
      "amountPaid": 120000.00,
      "changeAmount": 42230.00,
      "itemCount": 2,
      "transactionDate": "2025-01-15T10:35:00Z"
    }
  ],
  "totalCount": 50,
  "page": 1,
  "pageSize": 20
}
```

---

## Razor Pages Routes

| Path | Page | Description |
|------|------|-------------|
| `/` | Dashboard | Summary cards, quick actions |
| `/Login` | Login | Username/password form |
| `/Logout` | Logout | Sign out (POST only) |
| `/AccessDenied` | Access Denied | Error page |
| `/Products` | Product List | Table with search/filter |
| `/Products/Create` | Create Product | Form: name, SKU, description, price, category |
| `/Products/Edit/{id}` | Edit Product | Pre-filled edit form |
| `/Products/Details/{id}` | Product Details | Read-only detail view |
| `/Stock` | Stock Management | Inventory table with low-stock filter |
| `/Stock/Adjust` | Adjust Stock | Form: movement type, quantity, reason |
| `/Stock/History` | Stock History | Movement history table |
| `/POS` | Point of Sale | Product grid + cart sidebar |
| `/POS/Cart` | Cart Details | Full cart view + payment form |
| `/POS/Receipt` | Receipt | Printable receipt |
| `/Transactions` | Transaction History | Paginated table with date range |
| `/Transactions/Details` | Transaction Details | Full record with line items |
| `/Transactions/Report` | Daily Report | Summary cards, top products, payment breakdown |

---

## Error Handling

### API Errors

Semua error dikembalikan dalam format JSON:

```json
{
  "error": "Description of what went wrong"
}
```

### Razor Pages Errors

Error ditampilkan sebagai inline alert banners via `Model.ErrorMessage`.

---

## Status Codes

| Code | Description |
|------|-------------|
| `200` | Success |
| `201` | Created (POST successful) |
| `400` | Bad Request (validation error) |
| `401` | Unauthorized (not authenticated) |
| `403` | Forbidden (insufficient role) |
| `404` | Not Found |
| `500` | Internal Server Error |
