using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.DTOs;

public class CreateCommentRequest : IValidatableObject
{
    [MaxLength(500, ErrorMessage = "Komentar maksimal 500 karakter")]
    public string? Text { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Text))
            yield return new ValidationResult("Komentar tidak boleh kosong", new[] { nameof(Text) });
    }
}
