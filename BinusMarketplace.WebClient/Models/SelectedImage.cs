namespace BinusMarketplace.WebClient.Models;

public class SelectedImage
{
    public Guid Id { get; } = Guid.NewGuid();
    public string FileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public byte[] Bytes { get; init; } = Array.Empty<byte>();
    public string PreviewUrl { get; init; } = string.Empty;
}
