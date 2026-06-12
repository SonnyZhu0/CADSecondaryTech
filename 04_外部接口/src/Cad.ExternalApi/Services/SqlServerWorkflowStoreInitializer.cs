using Cad.ExternalApi.Options;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Cad.ExternalApi.Services;

public sealed class SqlServerWorkflowStoreInitializer : IWorkflowStoreInitializer
{
    private readonly PersistenceOptions _options;

    public SqlServerWorkflowStoreInitializer(IOptions<PersistenceOptions> options)
    {
        _options = options.Value;
    }

    public async Task EnsureCreatedAsync(CancellationToken cancellationToken)
    {
        var tableName = $"[{_options.SchemaName}].[{_options.TableName}]";
        var sql = $@"
IF OBJECT_ID(N'{_options.SchemaName}.{_options.TableName}', N'U') IS NULL
BEGIN
    CREATE TABLE {tableName}
    (
        WorkflowId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        WorkflowType INT NOT NULL,
        Status INT NOT NULL,
        CreatedAt DATETIMEOFFSET(7) NOT NULL,
        CompletedAt DATETIMEOFFSET(7) NULL,
        CorrelationId NVARCHAR(128) NOT NULL,
        SourceSystem NVARCHAR(64) NOT NULL,
        Message NVARCHAR(4000) NOT NULL,
        OutputsJson NVARCHAR(MAX) NOT NULL,
        UpdatedAt DATETIMEOFFSET(7) NOT NULL
    );

    CREATE INDEX IX_{_options.TableName}_CorrelationId ON {tableName}(CorrelationId);
    CREATE INDEX IX_{_options.TableName}_CreatedAt ON {tableName}(CreatedAt DESC);
END;
";

        await using var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
