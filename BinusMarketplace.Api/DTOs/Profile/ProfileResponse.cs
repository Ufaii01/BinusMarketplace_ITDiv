namespace BinusMarketplace.Api.DTOs;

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
