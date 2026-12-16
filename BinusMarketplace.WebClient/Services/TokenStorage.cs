using System.Text.Json;
using BinusMarketplace.WebClient.Models;
using Microsoft.JSInterop;

namespace BinusMarketplace.WebClient.Services;

public class TokenStorage
{
    private const string TokenKey = "bm_token";
    private const string UserKey = "bm_user";

    private readonly IJSRuntime js;

    public event Action? OnUserChanged;

    public TokenStorage(IJSRuntime js)
    {
        this.js = js;
    }

    public async Task SaveLogin(LoginResponse login)
    {
        await js.InvokeVoidAsync("localStorage.setItem", TokenKey, login.Token);
        await js.InvokeVoidAsync("localStorage.setItem", UserKey, JsonSerializer.Serialize(login));
        OnUserChanged?.Invoke();
    }

    public async Task<string?> GetToken()
    {
        return await js.InvokeAsync<string?>("localStorage.getItem", TokenKey);
    }

    public async Task<LoginResponse?> GetUser()
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", UserKey);
        if (string.IsNullOrEmpty(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<LoginResponse>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public async Task UpdateProfilePhoto(string? photoUrl)
    {
        var user = await GetUser();
        if (user == null)
        {
            return;
        }

        user.ProfilePhotoUrl = photoUrl;
        await js.InvokeVoidAsync("localStorage.setItem", UserKey, JsonSerializer.Serialize(user));
        OnUserChanged?.Invoke();
    }

    public async Task<bool> IsLoggedIn()
    {
        var token = await GetToken();
        var user = await GetUser();

        return !string.IsNullOrEmpty(token)
            && user != null
            && user.ExpiresAt > DateTime.UtcNow;
    }

    public async Task Clear()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        await js.InvokeVoidAsync("localStorage.removeItem", UserKey);
        OnUserChanged?.Invoke();
    }
}
