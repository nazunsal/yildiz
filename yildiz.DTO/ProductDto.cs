
using System.ComponentModel.DataAnnotations;

namespace yildiz.DTO;

public class ProductDto
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Ürün adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 100000000, ErrorMessage = "Ürün fiyatı sıfırdan büyük olmalıdır.")]
    public decimal Price { get; set; }

    [Range(0, 1000000, ErrorMessage = "Stok miktarı negatif olamaz.")]
    public int Stock { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kategori seçilmelidir.")]
    public int CategoryId { get; set; }
}
