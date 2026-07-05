namespace MyoOrderDispatcher.Auth;

public interface ITokenProvider
{
    /// <summary>Returns a bearer access token via the OAuth2 client-credentials grant.</summary>
    Task<string> GetAccessTokenAsync(CancellationToken ct);
}
