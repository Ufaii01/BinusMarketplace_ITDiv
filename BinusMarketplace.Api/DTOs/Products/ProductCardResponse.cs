namespace BinusMarketplace.Api.DTOs;

public class ProductCardResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool IsSold { get; set; }
    public DateTime CreatedAt { get; set; }
}
