using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MyoOrderDispatcher.Auth;
using MyoOrderDispatcher.Configuration;
using MyoOrderDispatcher.Models;

namespace MyoOrderDispatcher.Api;

public sealed class MyoOrderClient : IMyoOrderClient
{
    private const string Path = "/api/integrations/myo/orders";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never,
    };

    private readonly HttpClient _http;
    private readonly ITokenProvider _tokenProvider;
    private readonly MyoOptions _options;

    public MyoOrderClient(HttpClient http, ITokenProvider tokenProvider, IOptions<AppOptions> options)
    {
        _http = http;
        _tokenProvider = tokenProvider;
        _options = options.Value.MyO;
    }

    public async Task<SubmitResult> SubmitAsync(MyoOrderPayload payload, CancellationToken ct)
    {
        var token = await _tokenProvider.GetAccessTokenAsync(ct);
        var url = _options.IsTestMode ? $"{Path}?mode=test" : Path;

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(payload, options: JsonOptions),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await _http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
            return new SubmitResult(false, null, $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}: {body}");

        return new SubmitResult(true, TryReadId(body), null);
    }

    /// <summary>Best-effort extraction of an id/order number from the response body.</summary>
    private static string? TryReadId(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
            return null;
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return null;
            foreach (var name in new[] { "id", "orderId", "orderNumber", "webRequestId" })
            {
                if (doc.RootElement.TryGetProperty(name, out var value))
                    return value.ToString();
            }
        }
        catch (JsonException)
        {
            // Non-JSON body; nothing to extract.
        }
        return null;
    }
}
