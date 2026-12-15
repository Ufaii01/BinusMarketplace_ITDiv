using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.WebClient.Models;

public class RegisterRequest : IValidatableObject
{
    [Required(ErrorMessage = "Username wajib diisi")]
    [MaxLength(50, ErrorMessage = "Username maksimal 50 karakter")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi")]
    [MinLength(6, ErrorMessage = "Password minimal 6 karakter")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Re-type password wajib diisi")]
    [Compare(nameof(Password), ErrorMessage = "Kata sandi tidak cocok")]
    public string RetypePassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "First name wajib diisi")]
    [MaxLength(100, ErrorMessage = "First name maksimal 100 karakter")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name wajib diisi")]
    [MaxLength(100, ErrorMessage = "Last name maksimal 100 karakter")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number wajib diisi")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "Phone number hanya boleh berisi angka")]
    [MaxLength(20, ErrorMessage = "Phone number maksimal 20 digit")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Birth of date wajib diisi")]
    public DateOnly? BirthDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (BirthDate is null)
            yield break;

        var today = DateOnly.FromDateTime(DateTime.Today);

        if (BirthDate > today)
            yield return new ValidationResult("Tanggal lahir tidak boleh di masa depan", new[] { nameof(BirthDate) });
        else if (BirthDate > today.AddYears(-13))
            yield return new ValidationResult("Usia minimal 13 tahun", new[] { nameof(BirthDate) });
    }
}
