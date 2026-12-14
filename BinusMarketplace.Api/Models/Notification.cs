namespace BinusMarketplace.Api.Models;

public class Notification
{
    public int Id { get; set; }
    public int RecipientId { get; set; }
    public int SenderId { get; set; }
    public int ProductId { get; set; }
    public string MessagePreview { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User Recipient { get; set; } = null!;
    public User Sender { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
