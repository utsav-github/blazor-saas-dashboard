using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ProjectManagement.Web.Services;

public class ProjectDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "";
    public int OwnerId { get; set; }
    public string OwnerName { get; set; } = "";
    public DateTime CreatedDate { get; set; }
}

public class CreateProjectPayload
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int Status { get; set; }   // 0=Active,1=Completed,2=OnHold
    public int OwnerId { get; set; }
}

public class ProjectApiService
{
    private readonly IHttpClientFactory _factory;
    private readonly AppAuthService _auth;
    private static readonly JsonSerializerOptions _opts = new() { PropertyNameCaseInsensitive = true };

    public ProjectApiService(IHttpClientFactory factory, AppAuthService auth)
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

    public async Task<List<ProjectDto>> GetAllAsync()
    {
        var client = await GetClientAsync();
        var response = await client.GetAsync("api/projects");
        if (!response.IsSuccessStatusCode) return new();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<ProjectDto>>(json, _opts) ?? new();
    }

    public async Task<bool> CreateAsync(string name, string description, string status, int ownerId)
    {
        var client = await GetClientAsync();
        var statusInt = status switch { "Completed" => 1, "OnHold" => 2, _ => 0 };
        var payload = new CreateProjectPayload { Name = name, Description = description, Status = statusInt, OwnerId = ownerId };
        var response = await client.PostAsync("api/projects",
            new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(int id, string name, string description, string status, int ownerId)
    {
        var client = await GetClientAsync();
        var statusInt = status switch { "Completed" => 1, "OnHold" => 2, _ => 0 };
        var payload = new CreateProjectPayload { Name = name, Description = description, Status = statusInt, OwnerId = ownerId };
        var response = await client.PutAsync($"api/projects/{id}",
            new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = await GetClientAsync();
        var response = await client.DeleteAsync($"api/projects/{id}");
        return response.IsSuccessStatusCode;
    }
}
