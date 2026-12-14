using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.DTOs;

public class ChangePasswordRequest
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
