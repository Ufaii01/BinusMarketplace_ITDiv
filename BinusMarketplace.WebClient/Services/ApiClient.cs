using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BinusMarketplace.WebClient.Models;
using Microsoft.AspNetCore.Components;

namespace BinusMarketplace.WebClient.Services;

public class ApiClient
{
    private readonly HttpClient http;
    private readonly TokenStorage tokenStorage;
    private readonly NavigationManager navigation;

    public ApiClient(HttpClient http, TokenStorage tokenStorage, NavigationManager navigation)
    {
        this.http = http;
        this.tokenStorage = tokenStorage;
        this.navigation = navigation;
    }

    public string? GetImageUrl(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        {
            return path;
        }

        return new Uri(http.BaseAddress!, path.TrimStart('/')).ToString();
    }

    public Task<ApiResponse<T>> GetAsync<T>(string url)
    {
        return SendAsync<T>(new HttpRequestMessage(HttpMethod.Get, url));
    }

    public Task<ApiResponse<T>> PostJsonAsync<T>(string url, object body)
    {
        return SendAsync<T>(new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(body)
        });
    }

    public Task<ApiResponse<T>> PutJsonAsync<T>(string url, object body)
    {
        return SendAsync<T>(new HttpRequestMessage(HttpMethod.Put, url)
        {
            Content = JsonContent.Create(body)
        });
    }

    public Task<ApiResponse<T>> PatchAsync<T>(string url)
    {
        return SendAsync<T>(new HttpRequestMessage(HttpMethod.Patch, url));
    }

    public Task<ApiResponse<T>> DeleteAsync<T>(string url)
    {
        return SendAsync<T>(new HttpRequestMessage(HttpMethod.Delete, url));
    }

    public Task<ApiResponse<T>> SendFormAsync<T>(HttpMethod method, string url, MultipartFormDataContent form)
    {
        return SendAsync<T>(new HttpRequestMessage(method, url)
        {
            Content = form
        });
    }

    private async Task<ApiResponse<T>> SendAsync<T>(HttpRequestMessage request)
    {
        var token = await tokenStorage.GetToken();
        var hasToken = !string.IsNullOrEmpty(token);

        if (hasToken)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        HttpResponseMessage response;
        try
        {
            response = await http.SendAsync(request);
        }
        catch (HttpRequestException)
        {
            return new ApiResponse<T>
            {
                StatusCode = 0,
                Message = "Tidak dapat terhubung ke server, silakan coba lagi"
            };
        }

        var statusCode = (int)response.StatusCode;

        ApiResponse<T>? result = null;
        try
        {
            result = await response.Content.ReadFromJsonAsync<ApiResponse<T>>();
        }
        catch (JsonException)
        {
        }
        catch (NotSupportedException)
        {
        }

        result ??= new ApiResponse<T>
        {
            Message = DefaultMessage(statusCode)
        };
        result.StatusCode = statusCode;

        if (statusCode == 401 && hasToken)
        {
            await tokenStorage.Clear();
            navigation.NavigateTo("/login");
        }

        return result;
    }

    public static string ErrorMessage<T>(ApiResponse<T> result, bool isUpload = false)
    {
        if (isUpload && (result.StatusCode == 0 || result.StatusCode == 503 || result.StatusCode == 504))
        {
            return "Koneksi terputus saat mengunggah, silakan coba lagi";
        }

        if (result.Errors != null && result.Errors.Count > 0)
        {
            var first = result.Errors.Values.SelectMany(v => v).FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(first))
            {
                return first;
            }
        }

        return string.IsNullOrWhiteSpace(result.Message)
            ? "Terjadi kesalahan, silakan coba lagi"
            : result.Message;
    }

    private static string DefaultMessage(int statusCode)
    {
        return statusCode switch
        {
            401 => "Sesi Anda telah berakhir, silakan login kembali",
            403 => "Anda tidak memiliki akses",
            404 => "Data tidak ditemukan",
            429 => "Terlalu banyak percobaan, coba lagi nanti",
            503 or 504 => "Koneksi terputus, silakan coba lagi",
            >= 500 => "Terjadi kesalahan pada server",
            _ => "Terjadi kesalahan, silakan coba lagi"
        };
    }
}
