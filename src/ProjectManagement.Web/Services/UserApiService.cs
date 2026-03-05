using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ProjectManagement.Web.Services;

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
}

public class CreateUserDto
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "User";
}

public class UserApiService
{
    private readonly IHttpClientFactory _factory;
    private readonly AppAuthService _auth;
    private static readonly JsonSerializerOptions _opts = new() { PropertyNameCaseInsensitive = true };

    public UserApiService(IHttpClientFactory factory, AppAuthService auth)
    {
        _factory = factory;
        _auth = auth;
    }

    private async Task<HttpClient> GetClientAsync()
    {
        var client = _factory.CreateClient("API");
        var token = await _auth.GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var client = await GetClientAsync();
        var response = await client.GetAsync("api/users");
        if (!response.IsSuccessStatusCode) return new();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<UserDto>>(json, _opts) ?? new();
    }

    public async Task<(bool Success, string Message)> CreateAsync(CreateUserDto dto)
    {
        var client = await GetClientAsync();
        var response = await client.PostAsync("api/users", new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json"));
        if (response.IsSuccessStatusCode) return (true, "");
        var msg = await response.Content.ReadAsStringAsync();
        return (false, msg);
    }
}
