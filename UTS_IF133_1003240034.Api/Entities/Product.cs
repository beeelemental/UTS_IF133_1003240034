using System.ComponentModel.DataAnnotations;

namespace UTS_IF133_1003240034.Api.Entities;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kode produk wajib diisi.")]
    [StringLength(20, ErrorMessage = "Kode produk maksimal 20 karakter.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nama produk wajib diisi.")]
    [StringLength(100, ErrorMessage = "Nama produk maksimal 100 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Harga harus lebih dari 0.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stok tidak boleh negatif.")]
    public int Stock { get; set; }

    public bool IsActive { get; set; }
}