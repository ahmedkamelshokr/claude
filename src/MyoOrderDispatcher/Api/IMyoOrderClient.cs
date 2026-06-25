using MyoOrderDispatcher.Models;

namespace MyoOrderDispatcher.Api;

public readonly record struct SubmitResult(bool Success, string? ResponseId, string? Error);

public interface IMyoOrderClient
{
    /// <summary>POSTs a MyO order. Honors the configured test/live mode via the query string.</summary>
    Task<SubmitResult> SubmitAsync(MyoOrderPayload payload, CancellationToken ct);
}
