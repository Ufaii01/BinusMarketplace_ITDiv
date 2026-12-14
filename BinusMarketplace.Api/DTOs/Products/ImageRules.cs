using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.DTOs;

public static class ImageRules
{
    public const int MinImages = 1;
    public const int MaxImages = 10;
    public const long MaxProfilePhotoBytes = 2 * 1024 * 1024;

    public static readonly string[] ProductExtensions = { ".jpg", ".jpeg", ".png" };
    public static readonly string[] ProfileExtensions = { ".jpg", ".jpeg", ".png" };

    public static bool HasAllowedExtension(IFormFile file, string[] allowed)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return allowed.Contains(extension);
    }

    public static IEnumerable<ValidationResult> Validate(List<IFormFile> newFiles, int totalImages, string memberName)
    {
        if (totalImages < MinImages)
            yield return new ValidationResult("Foto minimal 1", new[] { memberName });

        if (totalImages > MaxImages)
            yield return new ValidationResult("Foto maksimal 10", new[] { memberName });

        if (newFiles.Any(f => !HasAllowedExtension(f, ProductExtensions)))
            yield return new ValidationResult("Format foto hanya .jpg, .jpeg, atau .png", new[] { memberName });
    }
}
