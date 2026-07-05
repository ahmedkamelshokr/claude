namespace MyoOrderDispatcher.Configuration;

/// <summary>Root configuration, bound from appsettings.json + environment variables.</summary>
public sealed class AppOptions
{
    public DatabaseOptions Database { get; set; } = new();
    public MyoOptions MyO { get; set; } = new();
    public AuthOptions Auth { get; set; } = new();
}

public sealed class DatabaseOptions
{
    /// <summary>SQL Server connection string. Env: ConnectionStrings__OrdersDb.</summary>
    public string OrdersDb { get; set; } = string.Empty;

    /// <summary>Status value selected for sending. Defaults to "Pending".</summary>
    public string PendingStatus { get; set; } = "Pending";

    /// <summary>Status written after a successful submission.</summary>
    public string SentStatus { get; set; } = "Sent";

    /// <summary>Status written after a failed submission.</summary>
    public string FailedStatus { get; set; } = "Failed";

    /// <summary>Safety cap on rows processed per run. 0 = no limit.</summary>
    public int BatchSize { get; set; } = 0;
}

public sealed class MyoOptions
{
    /// <summary>Base URL of the MyO API, e.g. https://api.example.com.</summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>"test" appends ?mode=test (validate-only); "live" submits for real.</summary>
    public string Mode { get; set; } = "test";

    public int TimeoutSeconds { get; set; } = 100;

    public bool IsTestMode => string.Equals(Mode, "test", StringComparison.OrdinalIgnoreCase);
}

public sealed class AuthOptions
{
    /// <summary>OAuth2 token endpoint (client credentials grant).</summary>
    public string TokenEndpoint { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
}
