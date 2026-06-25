using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyoOrderDispatcher.Api;
using MyoOrderDispatcher.Auth;
using MyoOrderDispatcher.Configuration;
using MyoOrderDispatcher.Data;
using MyoOrderDispatcher.Processing;

// Exit codes (read by the Kubernetes CronJob):
//   0 = run completed (rows may be individually marked Failed in the DB)
//   1 = fatal/infra failure (config invalid, DB unreachable, token fetch failed)
const int ExitOk = 0;
const int ExitFatal = 1;

var builder = Host.CreateApplicationBuilder(args);

// Config: appsettings.json (+ optional override) then environment variables (AKS-friendly).
builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
    .AddEnvironmentVariables();

builder.Services.AddOptions<AppOptions>().Bind(builder.Configuration);

// The connection string conventionally lives under ConnectionStrings:OrdersDb.
builder.Services.PostConfigure<AppOptions>(opts =>
{
    var fromConventional = builder.Configuration.GetConnectionString("OrdersDb");
    if (!string.IsNullOrWhiteSpace(fromConventional))
        opts.Database.OrdersDb = fromConventional;
});

builder.Services.AddSingleton<IOrderRepository, SqlOrderRepository>();
builder.Services.AddHttpClient<ITokenProvider, ClientCredentialsTokenProvider>();
builder.Services.AddHttpClient<IMyoOrderClient, MyoOrderClient>((sp, http) =>
{
    var myo = sp.GetRequiredService<IOptions<AppOptions>>().Value.MyO;
    http.BaseAddress = new Uri(myo.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(myo.TimeoutSeconds);
});
builder.Services.AddSingleton<OrderProcessor>();

using var host = builder.Build();

var logger = host.Services.GetRequiredService<ILogger<Program>>();
var options = host.Services.GetRequiredService<IOptions<AppOptions>>().Value;

try
{
    Validate(options);

    using var lifetime = new CancellationTokenSource();
    Console.CancelKeyPress += (_, e) => { e.Cancel = true; lifetime.Cancel(); };

    var processor = host.Services.GetRequiredService<OrderProcessor>();
    var summary = await processor.RunAsync(lifetime.Token);

    return ExitOk;
}
catch (OperationCanceledException)
{
    logger.LogWarning("Run cancelled.");
    return ExitFatal;
}
catch (Exception ex)
{
    logger.LogCritical(ex, "Fatal error; aborting run.");
    return ExitFatal;
}

static void Validate(AppOptions o)
{
    var missing = new List<string>();
    if (string.IsNullOrWhiteSpace(o.Database.OrdersDb)) missing.Add("ConnectionStrings:OrdersDb");
    if (string.IsNullOrWhiteSpace(o.MyO.BaseUrl)) missing.Add("MyO:BaseUrl");
    if (string.IsNullOrWhiteSpace(o.Auth.TokenEndpoint)) missing.Add("Auth:TokenEndpoint");
    if (string.IsNullOrWhiteSpace(o.Auth.ClientId)) missing.Add("Auth:ClientId");
    if (string.IsNullOrWhiteSpace(o.Auth.ClientSecret)) missing.Add("Auth:ClientSecret");
    if (missing.Count > 0)
        throw new InvalidOperationException("Missing required configuration: " + string.Join(", ", missing));
}

// Exposed so the WebApplicationFactory-style tooling can reference the entry assembly if needed.
public partial class Program;
