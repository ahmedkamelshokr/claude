using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyoOrderDispatcher.Api;
using MyoOrderDispatcher.Configuration;
using MyoOrderDispatcher.Data;
using MyoOrderDispatcher.Mapping;

namespace MyoOrderDispatcher.Processing;

public readonly record struct RunSummary(int Total, int Sent, int Failed);

/// <summary>
/// Single-run orchestrator: scan pending orders, map each to a MyO payload, submit, and
/// update its status. Per-row failures are isolated and recorded; they do not abort the run.
/// </summary>
public sealed class OrderProcessor
{
    private readonly IOrderRepository _repository;
    private readonly IMyoOrderClient _client;
    private readonly DatabaseOptions _dbOptions;
    private readonly MyoOptions _myoOptions;
    private readonly ILogger<OrderProcessor> _logger;

    public OrderProcessor(
        IOrderRepository repository,
        IMyoOrderClient client,
        IOptions<AppOptions> options,
        ILogger<OrderProcessor> logger)
    {
        _repository = repository;
        _client = client;
        _dbOptions = options.Value.Database;
        _myoOptions = options.Value.MyO;
        _logger = logger;
    }

    public async Task<RunSummary> RunAsync(CancellationToken ct)
    {
        var orders = await _repository.GetPendingOrdersAsync(_dbOptions.BatchSize, ct);
        _logger.LogInformation("Found {Count} pending order(s). Mode={Mode}.",
            orders.Count, _myoOptions.IsTestMode ? "test" : "live");

        int sent = 0, failed = 0;
        foreach (var order in orders)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var payload = OrderMapper.ToPayload(order);
                var result = await _client.SubmitAsync(payload, ct);

                if (result.Success)
                {
                    await _repository.MarkSentAsync(order.ID, result.ResponseId, ct);
                    sent++;
                    _logger.LogInformation("Order {Id} sent. ResponseId={ResponseId}.",
                        order.ID, result.ResponseId ?? "(none)");
                }
                else
                {
                    await _repository.MarkFailedAsync(order.ID, result.Error ?? "Unknown error", ct);
                    failed++;
                    _logger.LogWarning("Order {Id} failed: {Error}", order.ID, result.Error);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                failed++;
                _logger.LogError(ex, "Order {Id} threw while processing.", order.ID);
                await SafeMarkFailedAsync(order.ID, ex.Message, ct);
            }
        }

        var summary = new RunSummary(orders.Count, sent, failed);
        _logger.LogInformation("Run complete. Total={Total} Sent={Sent} Failed={Failed}.",
            summary.Total, summary.Sent, summary.Failed);
        return summary;
    }

    private async Task SafeMarkFailedAsync(long id, string error, CancellationToken ct)
    {
        try
        {
            await _repository.MarkFailedAsync(id, error, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not record failure status for order {Id}.", id);
        }
    }
}
