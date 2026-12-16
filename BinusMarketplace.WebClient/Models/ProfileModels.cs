using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.WebClient.Models;

public class ProfileResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Address { get; set; }
    public DateOnly BirthDate { get; set; }
    public string? ProfilePhotoUrl { get; set; }
}

public class ProfileFormModel
{
    [Required(ErrorMessage = "First name wajib diisi")]
    [MaxLength(100, ErrorMessage = "First name maksimal 100 karakter")]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100, ErrorMessage = "Last name maksimal 100 karakter")]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "Phone number wajib diisi")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "Phone number hanya boleh berisi angka")]
    [MaxLength(20, ErrorMessage = "Phone number maksimal 20 digit")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address wajib diisi")]
    [MaxLength(500, ErrorMessage = "Address maksimal 500 karakter")]
    public string Address { get; set; } = string.Empty;
}

public class ChangePasswordModel
{
    [Required(ErrorMessage = "Password lama wajib diisi")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password baru wajib diisi")]
    [MinLength(6, ErrorMessage = "Password baru minimal 6 karakter")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi password baru wajib diisi")]
    [Compare(nameof(NewPassword), ErrorMessage = "Sandi baru tidak cocok")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
