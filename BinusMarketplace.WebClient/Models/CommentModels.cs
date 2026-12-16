using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.WebClient.Models;

public class CommentResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CommentFormModel
{
    [Required(ErrorMessage = "Komentar tidak boleh kosong")]
    [MaxLength(500, ErrorMessage = "Komentar maksimal 500 karakter")]
    public string Text { get; set; } = string.Empty;
}
