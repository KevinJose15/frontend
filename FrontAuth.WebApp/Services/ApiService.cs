// FrontAuth.WebApp/Services/ApiService.cs
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace FrontAuth.WebApp.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private void TrySetAuth(string? token)
    {
        if (!string.IsNullOrWhiteSpace(token))
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        else
            _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<List<T>> GetAllAsync<T>(string endpoint, string? token = null)
    {
        TrySetAuth(token);
        using var resp = await _httpClient.GetAsync(endpoint);
        resp.EnsureSuccessStatusCode();
        var json = await resp.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data, string? token = null)
    {
        TrySetAuth(token);
        var payload = new StringContent(JsonSerializer.Serialize(data, _jsonOptions), Encoding.UTF8, "application/json");

        using var resp = await _httpClient.PostAsync(endpoint, payload);
        var body = await resp.Content.ReadAsStringAsync();

        if (!resp.IsSuccessStatusCode)
            throw new HttpRequestException($"POST {endpoint} => {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");

        return string.IsNullOrWhiteSpace(body)
            ? default
            : JsonSerializer.Deserialize<TResponse>(body, _jsonOptions);
    }
}
