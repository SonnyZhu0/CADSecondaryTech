using System.Text.Json;
using Cad.ExternalApi.Options;
using Cad.Workflow.Contracts.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Cad.ExternalApi.Services;

public sealed class SqlServerWorkflowStore : IWorkflowStore
{
    private readonly PersistenceOptions _options;

    public SqlServerWorkflowStore(IOptions<PersistenceOptions> options)
    {
        _options = options.Value;
    }

    public async Task AddAsync(WorkflowRecord record, CancellationToken cancellationToken)
    {
        var sql = $@"
INSERT INTO [{_options.SchemaName}].[{_options.TableName}]
(WorkflowId, WorkflowType, Status, CreatedAt, CompletedAt, CorrelationId, SourceSystem, Message, OutputsJson, UpdatedAt)
VALUES
(@WorkflowId, @WorkflowType, @Status, @CreatedAt, @CompletedAt, @CorrelationId, @SourceSystem, @Message, @OutputsJson, @UpdatedAt);
";

        await using var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        FillParameters(command, record);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<WorkflowRecord?> GetAsync(Guid workflowId, CancellationToken cancellationToken)
    {
        var sql = $@"
SELECT WorkflowId, WorkflowType, Status, CreatedAt, CompletedAt, CorrelationId, SourceSystem, Message, OutputsJson
FROM [{_options.SchemaName}].[{_options.TableName}]
WHERE WorkflowId = @WorkflowId;
";

        await using var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@WorkflowId", workflowId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        var outputsJson = reader.GetString(8);
        var outputs = JsonSerializer.Deserialize<Dictionary<string, string>>(outputsJson) ?? new Dictionary<string, string>();

        var record = new WorkflowRecord
        {
            WorkflowId = reader.GetGuid(0),
            WorkflowType = (WorkflowType)reader.GetInt32(1),
            Status = (WorkflowStatus)reader.GetInt32(2),
            CreatedAt = reader.GetFieldValue<DateTimeOffset>(3),
            CompletedAt = reader.IsDBNull(4) ? null : reader.GetFieldValue<DateTimeOffset>(4),
            CorrelationId = reader.GetString(5),
            SourceSystem = reader.GetString(6),
            Message = reader.GetString(7)
        };

        foreach (var kv in outputs)
        {
            record.Outputs[kv.Key] = kv.Value;
        }

        return record;
    }

    public async Task UpdateAsync(WorkflowRecord record, CancellationToken cancellationToken)
    {
        var sql = $@"
UPDATE [{_options.SchemaName}].[{_options.TableName}]
SET WorkflowType = @WorkflowType,
    Status = @Status,
    CreatedAt = @CreatedAt,
    CompletedAt = @CompletedAt,
    CorrelationId = @CorrelationId,
    SourceSystem = @SourceSystem,
    Message = @Message,
    OutputsJson = @OutputsJson,
    UpdatedAt = @UpdatedAt
WHERE WorkflowId = @WorkflowId;
";

        await using var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        FillParameters(command, record);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void FillParameters(SqlCommand command, WorkflowRecord record)
    {
        command.Parameters.AddWithValue("@WorkflowId", record.WorkflowId);
        command.Parameters.AddWithValue("@WorkflowType", (int)record.WorkflowType);
        command.Parameters.AddWithValue("@Status", (int)record.Status);
        command.Parameters.AddWithValue("@CreatedAt", record.CreatedAt);
        command.Parameters.AddWithValue("@CompletedAt", (object?)record.CompletedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@CorrelationId", record.CorrelationId);
        command.Parameters.AddWithValue("@SourceSystem", record.SourceSystem);
        command.Parameters.AddWithValue("@Message", record.Message);
        command.Parameters.AddWithValue("@OutputsJson", JsonSerializer.Serialize(record.Outputs));
        command.Parameters.AddWithValue("@UpdatedAt", DateTimeOffset.UtcNow);
    }
}
