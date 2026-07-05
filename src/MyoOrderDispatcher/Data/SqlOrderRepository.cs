using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using MyoOrderDispatcher.Configuration;

namespace MyoOrderDispatcher.Data;

public sealed class SqlOrderRepository : IOrderRepository
{
    private readonly DatabaseOptions _options;

    public SqlOrderRepository(IOptions<AppOptions> options)
    {
        _options = options.Value.Database;
    }

    public async Task<IReadOnlyList<PendingOrder>> GetPendingOrdersAsync(int batchSize, CancellationToken ct)
    {
        var top = batchSize > 0 ? $"TOP ({batchSize}) " : string.Empty;
        var sql = $"SELECT {top}* FROM dbo.Orders WHERE Status = @Status ORDER BY ID";

        await using var conn = new SqlConnection(_options.OrdersDb);
        var cmd = new CommandDefinition(sql, new { Status = _options.PendingStatus }, cancellationToken: ct);
        var rows = await conn.QueryAsync<PendingOrder>(cmd);
        return rows.AsList();
    }

    public async Task MarkSentAsync(long id, string? responseId, CancellationToken ct)
    {
        const string sql = @"UPDATE dbo.Orders
                             SET Status = @Status, SentAt = SYSUTCDATETIME(),
                                 ResponseId = @ResponseId, ErrorMessage = NULL
                             WHERE ID = @Id";
        await using var conn = new SqlConnection(_options.OrdersDb);
        var cmd = new CommandDefinition(sql,
            new { Id = id, Status = _options.SentStatus, ResponseId = responseId },
            cancellationToken: ct);
        await conn.ExecuteAsync(cmd);
    }

    public async Task MarkFailedAsync(long id, string error, CancellationToken ct)
    {
        const string sql = @"UPDATE dbo.Orders
                             SET Status = @Status, ErrorMessage = @Error
                             WHERE ID = @Id";
        await using var conn = new SqlConnection(_options.OrdersDb);
        var cmd = new CommandDefinition(sql,
            new { Id = id, Status = _options.FailedStatus, Error = Truncate(error, 4000) },
            cancellationToken: ct);
        await conn.ExecuteAsync(cmd);
    }

    private static string Truncate(string value, int max)
        => value.Length <= max ? value : value[..max];
}
