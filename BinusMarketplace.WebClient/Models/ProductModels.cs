namespace BinusMarketplace.WebClient.Models;

public class ProductCardResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool IsSold { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ProductDetailResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsSold { get; set; }
    public bool IsOwner { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ProductImageResponse> Images { get; set; } = new();
    public SellerInfoResponse? Seller { get; set; }
}

public class ProductImageResponse
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
}

public class SellerInfoResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public DateTime? LastLoginAt { get; set; }
}
