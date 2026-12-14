using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.DTOs;

public class UpdateProfileRequest : IValidatableObject
{
    [Required(ErrorMessage = "First name wajib diisi")]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "Phone number wajib diisi")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "Phone number hanya boleh berisi angka")]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address wajib diisi")]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    public IFormFile? Photo { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Photo is null)
            yield break;

        if (!ImageRules.HasAllowedExtension(Photo, ImageRules.ProfileExtensions))
            yield return new ValidationResult("Foto profil hanya boleh JPG atau PNG", new[] { nameof(Photo) });

        if (Photo.Length > ImageRules.MaxProfilePhotoBytes)
            yield return new ValidationResult("Ukuran foto profil maksimal 2MB", new[] { nameof(Photo) });
    }
}
