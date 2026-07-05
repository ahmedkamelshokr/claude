namespace MyoOrderDispatcher.Data;

public interface IOrderRepository
{
    /// <summary>Loads orders in the configured "pending" status.</summary>
    Task<IReadOnlyList<PendingOrder>> GetPendingOrdersAsync(int batchSize, CancellationToken ct);

    /// <summary>Marks an order as successfully sent, recording the API response id.</summary>
    Task MarkSentAsync(long id, string? responseId, CancellationToken ct);

    /// <summary>Marks an order as failed, recording the error message.</summary>
    Task MarkFailedAsync(long id, string error, CancellationToken ct);
}
