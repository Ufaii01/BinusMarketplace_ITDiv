using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.DTOs;

public class CreateProductRequest : IValidatableObject
{
    [Required(ErrorMessage = "Nama produk wajib diisi")]
    [MaxLength(150, ErrorMessage = "Nama produk maksimal 150 karakter")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Harga wajib diisi")]
    [Range(typeof(decimal), "1", "999999999999", ErrorMessage = "Harga harus lebih besar dari 0")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Deskripsi wajib diisi")]
    [MaxLength(2000, ErrorMessage = "Deskripsi maksimal 2000 karakter")]
    public string Description { get; set; } = string.Empty;

    public List<IFormFile> Images { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var error in ImageRules.Validate(Images, Images.Count, nameof(Images)))
            yield return error;
    }
}
