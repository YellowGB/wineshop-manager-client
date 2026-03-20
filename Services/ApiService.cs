using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WineshopManagerClient.Models;

namespace WineshopManagerClient.Services;

public sealed class ApiService
{
    public static ApiService Instance { get; } = new();

    private ApiService() { }

    private readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("http://localhost:5180/api/")
    };

    private string? _token;

    public bool IsAuthenticated => _token is not null;

    // Once called, every future request made through _httpClient
    // will automatically include "Authorization: Bearer <token>".
    public void SetToken(string token)
    {
        _token = token;
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<string?> LoginAsync(string email, string password)
    {
        var body = new { email, password };
        var response = await _httpClient.PostAsJsonAsync("auth/login", body);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return result?.Token;
    }

    // Just a small class to deserialize the { "token": "..." } JSON response.
    private class LoginResponse
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = "";
    }

    // GET /wines — returns the full list of wines from the API.
    public async Task<List<Wine>> GetWinesAsync()
    {
        var response = await _httpClient.GetAsync("wines");
        response.EnsureSuccessStatusCode();

        var wines = await response.Content.ReadFromJsonAsync<List<Wine>>();
        return wines ?? [];
    }
}
