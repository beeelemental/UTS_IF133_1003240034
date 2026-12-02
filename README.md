# UTS IF133 - Pemrograman .NET

Project `UTS_IF133_1003240034` adalah ASP.NET Core Web API berbasis
controller dengan Entity Framework Core dan SQLite.

## Fitur saat ini

- CRUD Product melalui `ProductsController`
- Entity Framework Core dengan database SQLite
- DTO Product dan validasi request
- Swagger/OpenAPI
- Global exception handling dengan response ProblemDetails
- Logging menggunakan `ILogger`
- Operasi CRUD asynchronous

Autentikasi, authorization, dan konfigurasi CORS khusus dari project P06
telah dihapus. Entity Product, DTO Product, database, dan migration yang
ada tetap dipertahankan.

## Menjalankan project

```powershell
dotnet build
dotnet run --project .\UTS_IF133_1003240034.Api
```

Swagger UI tersedia saat aplikasi berjalan dalam environment Development.
Connection string SQLite menggunakan `Data Source=inventory.db`.

## Endpoint Product

| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/Products` | Mengambil seluruh Product |
| GET | `/api/Products/{id}` | Mengambil Product berdasarkan ID |
| POST | `/api/Products` | Membuat Product baru |
| PUT | `/api/Products/{id}` | Memperbarui Product |
| DELETE | `/api/Products/{id}` | Menghapus Product |
