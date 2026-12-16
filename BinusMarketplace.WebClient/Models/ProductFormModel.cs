using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace BinusMarketplace.WebClient.Models;

public class ProductFormModel : IValidatableObject
{
    [Required(ErrorMessage = "Nama produk wajib diisi")]
    [MaxLength(150, ErrorMessage = "Nama produk maksimal 150 karakter")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Harga wajib diisi")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "Harga hanya boleh berisi angka, tanpa titik atau koma")]
    [MaxLength(12, ErrorMessage = "Harga terlalu besar")]
    public string Price { get; set; } = string.Empty;

    [Required(ErrorMessage = "Deskripsi wajib diisi")]
    [MaxLength(2000, ErrorMessage = "Deskripsi maksimal 2000 karakter")]
    public string Description { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (decimal.TryParse(Price, NumberStyles.None, CultureInfo.InvariantCulture, out var value) && value <= 0)
        {
            yield return new ValidationResult("Harga harus lebih besar dari 0", new[] { nameof(Price) });
        }
    }
}
