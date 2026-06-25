using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using MyoOrderDispatcher.Configuration;

namespace MyoOrderDispatcher.Auth;

/// <summary>
/// Fetches a bearer token using the OAuth2 client-credentials grant. The service runs once,
/// so a single token is acquired per process; the result is cached for the run's lifetime.
/// </summary>
public sealed class ClientCredentialsTokenProvider : ITokenProvider
{
    private readonly HttpClient _http;
    private readonly AuthOptions _options;
    private string? _cached;

    public ClientCredentialsTokenProvider(HttpClient http, IOptions<AppOptions> options)
    {
        _http = http;
        _options = options.Value.Auth;
    }

    public async Task<string> GetAccessTokenAsync(CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(_cached))
            return _cached;

        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
        };
        if (!string.IsNullOrWhiteSpace(_options.Scope))
            form["scope"] = _options.Scope;

        using var request = new HttpRequestMessage(HttpMethod.Post, _options.TokenEndpoint)
        {
            Content = new FormUrlEncodedContent(form),
        };

        using var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(
                $"Token request failed: {(int)response.StatusCode} {response.ReasonPhrase}. {body}");
        }

        var token = await response.Content.ReadFromJsonAsync<TokenResponse>(ct)
                    ?? throw new InvalidOperationException("Token endpoint returned an empty body.");
        if (string.IsNullOrWhiteSpace(token.AccessToken))
            throw new InvalidOperationException("Token endpoint returned no access_token.");

        _cached = token.AccessToken;
        return _cached;
    }

    private sealed class TokenResponse
    {
        [JsonPropertyName("access_token")] public string? AccessToken { get; set; }
        [JsonPropertyName("token_type")] public string? TokenType { get; set; }
        [JsonPropertyName("expires_in")] public int ExpiresIn { get; set; }
    }
}
