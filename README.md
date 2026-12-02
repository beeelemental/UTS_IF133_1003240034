# UTS IF133 - Pemrograman .NET
## Product Inventory API

### Identitas

- **Nama:** Budi Slamet Riyadi
- **NIM:** 1003240034
- **Link Repository:** [UTS_IF133_1003240034](https://github.com/beeelemental/UTS_IF133_1003240034)

## 1. Deskripsi

Product Inventory API adalah ASP.NET Core Web API untuk mengelola data
Product dalam inventory. API menyediakan operasi CRUD, menyimpan data
menggunakan SQLite, dan menggunakan DTO untuk kontrak request serta
response.

## 2. Teknologi

- .NET 10
- ASP.NET Core Web API berbasis Controller
- Entity Framework Core
- SQLite
- OpenAPI dan Swagger UI
- `ILogger`

## 3. Struktur Project

```text
UTS_IF133_1003240034/
├── UTS_IF133_1003240034.slnx
├── README.md
└── UTS_IF133_1003240034.Api/
    ├── Controllers/
    ├── Data/
    ├── Dtos/
    ├── Entities/
    ├── Migrations/
    ├── Properties/
    ├── Program.cs
    ├── appsettings.json
    ├── inventory.db
    └── UTS_IF133_1003240034.Api.csproj
```

## 4. Entity Product

Entity `Product` merepresentasikan data yang disimpan di database.
Field-nya adalah:

| Field | Tipe |
|---|---|
| `Id` | `int` |
| `Code` | `string` |
| `Name` | `string` |
| `Price` | `decimal` |
| `Stock` | `int` |
| `IsActive` | `bool` |

Database memiliki unique index `IX_Products_Code` untuk memastikan nilai
`Code` tidak berulang.

## 5. DTO

API menggunakan DTO untuk memisahkan entity database dari kontrak API:

- `CreateProductDto`: `Code`, `Name`, `Price`, `Stock`, `IsActive`.
- `UpdateProductDto`: `Code`, `Name`, `Price`, `Stock`, `IsActive`.
- `ProductReadDto`: `Id`, `Code`, `Name`, `Price`, `Stock`, `IsActive`.

Entity database tidak diekspos langsung sebagai kontrak request atau
response.

## 6. Validasi

Validasi request menggunakan Data Annotations:

- `Code` wajib diisi dan maksimal 20 karakter.
- `Name` wajib diisi dan maksimal 100 karakter.
- `Price` harus lebih besar dari 0.
- `Stock` harus lebih besar atau sama dengan 0.

Request yang tidak memenuhi validasi menghasilkan `400 Bad Request`.

## 7. Endpoint

| Method | Endpoint | Sukses | Error relevan |
|---|---|---|---|
| GET | `/api/Products` | `200 OK` | `500 Internal Server Error` |
| GET | `/api/Products/{id}` | `200 OK` | `404 Not Found`, `500 Internal Server Error` |
| POST | `/api/Products` | `201 Created` | `400 Bad Request`, `409 Conflict`, `500 Internal Server Error` |
| PUT | `/api/Products/{id}` | `204 No Content` | `400 Bad Request`, `404 Not Found`, `409 Conflict`, `500 Internal Server Error` |
| DELETE | `/api/Products/{id}` | `204 No Content` | `404 Not Found`, `500 Internal Server Error` |

Berikut tampilan endpoint CRUD Product yang tersedia di Swagger UI.

![Swagger CRUD Products](docs/images/swagger-endpoints.png)

## 8. Status Code

- `200 OK`: request GET berhasil.
- `201 Created`: Product berhasil dibuat.
- `204 No Content`: update atau penghapusan berhasil.
- `400 Bad Request`: request tidak lolos validasi.
- `404 Not Found`: Product dengan ID yang diminta tidak ditemukan.
- `409 Conflict`: `Code` sudah digunakan oleh Product lain.
- `500 Internal Server Error`: terjadi kesalahan tak terduga di server.

## 9. Duplicate Code

Sebelum membuat atau memperbarui Product, aplikasi memeriksa `Code`
duplikat secara asynchronous menggunakan EF Core `AnyAsync`. Jika kode
sudah digunakan, API mengembalikan `409 Conflict` dengan response
`ProblemDetails`. Database juga melindungi keunikan `Code` melalui unique
index `IX_Products_Code`.

Gambar berikut menunjukkan response saat duplicate Code menghasilkan
`409 Conflict`.

![Duplicate Code 409 Conflict](docs/images/duplicate-code-409.png)

## 10. Error Handling

- Validation error ditangani oleh `[ApiController]`.
- Product yang tidak ditemukan menghasilkan `404 Not Found` dengan
  `ProblemDetails`.
- Duplicate `Code` menghasilkan `409 Conflict` dengan `ProblemDetails`.
- Unexpected error ditangani oleh global exception handler dan
  menghasilkan `500 Internal Server Error`.
- Stack trace dan detail internal tidak dikirim kepada client.

## 11. Logging

Aplikasi menggunakan `ILogger` untuk mencatat aktivitas:

- `Information` untuk create, update, dan delete yang berhasil.
- `Warning` untuk Product yang tidak ditemukan dan duplicate `Code`.
- `Error` untuk unexpected exception.

## 12. Async EF Core

Operasi database menggunakan API asynchronous EF Core:

- `ToListAsync` untuk mengambil daftar Product.
- `FindAsync` untuk mencari Product berdasarkan ID.
- `AnyAsync` untuk memeriksa duplicate `Code`.
- `SaveChangesAsync` untuk menyimpan perubahan.

## 13. Database dan Migration

Database menggunakan SQLite dengan connection string:

```text
Data Source=inventory.db
```

Migration yang disertakan adalah `InitialCreate`. Migration membuat tabel
`Products` dengan field `Id`, `Code`, `Name`, `Price`, `Stock`, dan
`IsActive`, serta unique index pada `Code`.

Berikut bukti migration `InitialCreate` dan konfigurasi DbContext.

![EF Core Migration dan DbContext](docs/images/migration-dbcontext.png)

## 14. Cara Menjalankan

Jalankan perintah berikut dari root solution:

```powershell
dotnet restore
dotnet ef database update --project .\UTS_IF133_1003240034.Api
dotnet build
dotnet run --project .\UTS_IF133_1003240034.Api
```

Swagger UI tersedia saat aplikasi berjalan pada environment Development.

## 15. Contoh POST

Kirim request berikut ke `POST /api/Products`:

```json
{
  "code": "PRD-001",
  "name": "Keyboard Mechanical",
  "price": 750000,
  "stock": 12,
  "isActive": true
}
```

Berikut bukti response `201 Created` saat membuat Product.

![POST Product 201 Created](docs/images/post-product-201.png)

## 16. Ringkasan Hasil Pengujian

Pengujian fungsional mencakup:

- GET saat daftar kosong: `200 OK`.
- POST Product valid: `201 Created`.
- GET Product berdasarkan ID: `200 OK`.
- POST dengan duplicate `Code`: `409 Conflict`.
- Request dengan `Code` tidak valid: `400 Bad Request`.
- Request dengan `Price` tidak valid: `400 Bad Request`.
- Product tidak ditemukan: `404 Not Found`.
- PUT Product: `204 No Content`.
- Data tetap tersimpan setelah update.
- DELETE Product: `204 No Content`.
- GET setelah Product dihapus: `404 Not Found`.
- Logging level `Information` dan `Warning`.

## 17. Catatan Source

- Folder `bin/` dan `obj/` tidak disimpan di repository.
- File migration disertakan.
- `inventory.db` disertakan sebagai database demonstrasi.
- Tidak ada secret, password, atau token di dalam project.
