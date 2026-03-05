using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Blazored.LocalStorage;

namespace ProjectManagement.Web.Services;

public class AppAuthService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILocalStorageService _localStorage;
    private readonly JwtAuthStateProvider _authProvider;
    private static readonly JsonSerializerOptions _jsonOpts = new() { PropertyNameCaseInsensitive = true };

    public AppAuthService(IHttpClientFactory httpClientFactory, ILocalStorageService localStorage, JwtAuthStateProvider authProvider)
    {
        _httpClientFactory = httpClientFactory;
        _localStorage = localStorage;
        _authProvider = authProvider;
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("API");
            var body = JsonSerializer.Serialize(new { email, password });
            var response = await client.PostAsync("api/auth/login", new StringContent(body, Encoding.UTF8, "application/json"));
            if (!response.IsSuccessStatusCode) return false;

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<AuthResponse>(json, _jsonOpts);
            if (result == null || string.IsNullOrWhiteSpace(result.Token)) return false;

            await _localStorage.SetItemAsStringAsync("authToken", result.Token);
            await _localStorage.SetItemAsStringAsync("userName", result.Name);
            await _localStorage.SetItemAsStringAsync("userRole", result.Role);
            _authProvider.NotifyAuthChanged();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("authToken");
        await _localStorage.RemoveItemAsync("userName");
        await _localStorage.RemoveItemAsync("userRole");
        _authProvider.NotifyAuthChanged();
    }

    public async Task<string> GetTokenAsync() =>
        await _localStorage.GetItemAsStringAsync("authToken") ?? string.Empty;

    public async Task<string> GetUserNameAsync() =>
        await _localStorage.GetItemAsStringAsync("userName") ?? string.Empty;

    public async Task<string> GetUserRoleAsync() =>
        await _localStorage.GetItemAsStringAsync("userRole") ?? string.Empty;

    private class AuthResponse { public string Token { get; set; } = ""; public string Name { get; set; } = ""; public string Role { get; set; } = ""; }
}
