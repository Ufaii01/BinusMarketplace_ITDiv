using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.DTOs;

public class UpdateProductRequest : IValidatableObject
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

    public List<int> KeepImageIds { get; set; } = new();

    public List<IFormFile> NewImages { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var totalImages = KeepImageIds.Count + NewImages.Count;

        foreach (var error in ImageRules.Validate(NewImages, totalImages, nameof(NewImages)))
            yield return error;
    }
}
