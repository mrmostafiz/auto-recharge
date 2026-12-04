using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AutoRecharge.Desktop.Models;

namespace AutoRecharge.Desktop.Services;

public sealed class ApiClientService
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public string? AccessToken { get; private set; }
    public string? RefreshToken { get; private set; }
    public UserProfileDto? CurrentUser { get; private set; }

    public ApiClientService(HttpClient http)
    {
        _http = http;
    }

    public bool IsAdmin => CurrentUser?.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase) == true;
    public bool IsManager => CurrentUser?.Roles.Contains("Manager", StringComparer.OrdinalIgnoreCase) == true;

    public async Task<HealthStatusDto?> GetHealthAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<HealthStatusDto>("/api/health", JsonOpts);
        }
        catch
        {
            return null;
        }
    }

    public async Task<BootstrapStatusResponse> GetBootstrapStatusAsync()
    {
        var resp = await _http.GetAsync("/api/auth/bootstrap-status");
        await EnsureSuccessAsync(resp);
        return (await resp.Content.ReadFromJsonAsync<BootstrapStatusResponse>(JsonOpts))!;
    }

    public async Task<AuthResponse> BootstrapAdminAsync(BootstrapAdminRequest request)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/bootstrap-admin", request, JsonOpts);
        await EnsureSuccessAsync(resp);
        var auth = (await resp.Content.ReadFromJsonAsync<AuthResponse>(JsonOpts))!;
        SetSession(auth);
        return auth;
    }

    public async Task<AuthResponse> LoginAsync(string username, string password)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password), JsonOpts);
        await EnsureSuccessAsync(resp);
        var auth = (await resp.Content.ReadFromJsonAsync<AuthResponse>(JsonOpts))!;
        SetSession(auth);
        return auth;
    }

    public async Task LogoutAsync()
    {
        try
        {
            if (!string.IsNullOrEmpty(AccessToken))
                await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Post, "/api/auth/logout"));
        }
        finally
        {
            AccessToken = null;
            RefreshToken = null;
            CurrentUser = null;
        }
    }

    public async Task<ApplicationSettingsDto> GetApplicationSettingsAsync()
    {
        var resp = await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Get, "/api/settings/application"));
        await EnsureSuccessAsync(resp);
        return (await resp.Content.ReadFromJsonAsync<ApplicationSettingsDto>(JsonOpts))!;
    }

    public async Task<ApplicationSettingsDto> UpdateApplicationSettingsAsync(UpdateApplicationSettingsRequest req)
    {
        var resp = await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Put, "/api/settings/application")
        {
            Content = JsonContent.Create(req, options: JsonOpts)
        });
        await EnsureSuccessAsync(resp);
        return (await resp.Content.ReadFromJsonAsync<ApplicationSettingsDto>(JsonOpts))!;
    }

    public async Task<IReadOnlyList<OperatorDto>> GetOperatorsAsync()
    {
        var resp = await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Get, "/api/settings/operators"));
        await EnsureSuccessAsync(resp);
        return (await resp.Content.ReadFromJsonAsync<List<OperatorDto>>(JsonOpts)) ?? [];
    }

    public async Task<ProviderConfigurationDto> GetProviderConfigAsync()
    {
        var resp = await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Get, "/api/settings/provider"));
        await EnsureSuccessAsync(resp);
        return (await resp.Content.ReadFromJsonAsync<ProviderConfigurationDto>(JsonOpts))!;
    }

    public async Task<ProviderConfigurationDto> UpdateProviderConfigAsync(UpdateProviderConfigurationRequest req)
    {
        var resp = await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Put, "/api/settings/provider")
        {
            Content = JsonContent.Create(req, options: JsonOpts)
        });
        await EnsureSuccessAsync(resp);
        return (await resp.Content.ReadFromJsonAsync<ProviderConfigurationDto>(JsonOpts))!;
    }

    public async Task<IReadOnlyList<UserSummaryDto>> GetUsersAsync(string? search = null)
    {
        var url = string.IsNullOrWhiteSpace(search) ? "/api/users" : $"/api/users?search={Uri.EscapeDataString(search)}";
        var resp = await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Get, url));
        await EnsureSuccessAsync(resp);
        return (await resp.Content.ReadFromJsonAsync<List<UserSummaryDto>>(JsonOpts)) ?? [];
    }

    public async Task<UserSummaryDto> CreateUserAsync(CreateUserRequest req)
    {
        var resp = await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Post, "/api/users")
        {
            Content = JsonContent.Create(req, options: JsonOpts)
        });
        await EnsureSuccessAsync(resp);
        return (await resp.Content.ReadFromJsonAsync<UserSummaryDto>(JsonOpts))!;
    }

    public async Task<UserSummaryDto> UpdateUserAsync(Guid id, UpdateUserRequest req)
    {
        var resp = await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Put, $"/api/users/{id}")
        {
            Content = JsonContent.Create(req, options: JsonOpts)
        });
        await EnsureSuccessAsync(resp);
        return (await resp.Content.ReadFromJsonAsync<UserSummaryDto>(JsonOpts))!;
    }

    public async Task ResetUserPasswordAsync(Guid id, string newPassword)
    {
        var resp = await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Post, $"/api/users/{id}/reset-password")
        {
            Content = JsonContent.Create(new ResetUserPasswordRequest(newPassword), options: JsonOpts)
        });
        await EnsureSuccessAsync(resp);
    }

    private void SetSession(AuthResponse auth)
    {
        AccessToken = auth.AccessToken;
        RefreshToken = auth.RefreshToken;
        CurrentUser = auth.User;
    }

    private async Task<HttpResponseMessage> SendAuthorizedAsync(Func<HttpRequestMessage> buildRequest)
    {
        var req = buildRequest();
        if (!string.IsNullOrEmpty(AccessToken))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);

        var resp = await _http.SendAsync(req);
        if (resp.StatusCode == HttpStatusCode.Unauthorized && !string.IsNullOrEmpty(RefreshToken))
        {
            var refreshResp = await _http.PostAsJsonAsync("/api/auth/refresh", new RefreshTokenRequest(RefreshToken), JsonOpts);
            if (refreshResp.IsSuccessStatusCode)
            {
                var auth = await refreshResp.Content.ReadFromJsonAsync<AuthResponse>(JsonOpts);
                if (auth != null)
                {
                    SetSession(auth);
                    var retry = buildRequest();
                    retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
                    resp.Dispose();
                    return await _http.SendAsync(retry);
                }
            }
        }
        return resp;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage resp)
    {
        if (resp.IsSuccessStatusCode) return;
        var body = await resp.Content.ReadAsStringAsync();
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var err))
                throw new InvalidOperationException(err.GetString() ?? resp.ReasonPhrase);
        }
        catch (JsonException) { }
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(body) ? $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}" : body);
    }
}
