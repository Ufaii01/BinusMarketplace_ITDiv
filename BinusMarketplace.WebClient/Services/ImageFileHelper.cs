using System.Net.Http.Headers;
using BinusMarketplace.WebClient.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BinusMarketplace.WebClient.Services;

public static class ImageFileHelper
{
    public const string AcceptAttribute = ".jpg,.jpeg,.png";

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

    public static bool IsAllowed(IBrowserFile file)
    {
        var extension = Path.GetExtension(file.Name).ToLowerInvariant();
        return AllowedExtensions.Contains(extension);
    }

    public static async Task<SelectedImage> ReadAsync(IBrowserFile file, long maxBytes)
    {
        using var stream = file.OpenReadStream(maxBytes);
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory);

        var bytes = memory.ToArray();
        var extension = Path.GetExtension(file.Name).ToLowerInvariant();
        var contentType = extension == ".png" ? "image/png" : "image/jpeg";

        return new SelectedImage
        {
            FileName = file.Name,
            ContentType = contentType,
            Bytes = bytes,
            PreviewUrl = $"data:{contentType};base64,{Convert.ToBase64String(bytes)}"
        };
    }

    public static ByteArrayContent ToContent(SelectedImage image)
    {
        var content = new ByteArrayContent(image.Bytes);
        content.Headers.ContentType = new MediaTypeHeaderValue(image.ContentType);
        return content;
    }
}
