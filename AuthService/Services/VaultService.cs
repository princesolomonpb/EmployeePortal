using System.Text.Json;

namespace AuthService.Services;

public class VaultService
{
    private readonly HttpClient _httpClient;

    public VaultService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GetJwtSecret()
    {
        _httpClient.DefaultRequestHeaders.Add(
            "X-Vault-Token",
            "root");

        var response = await _httpClient.GetAsync(
            "http://host.docker.internal:8200/v1/kv/data/my-jwt-secret");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(json);

        return document
            .RootElement
            .GetProperty("data")
            .GetProperty("data")
            .GetProperty("JwtKey")
            .GetString();
    }
}