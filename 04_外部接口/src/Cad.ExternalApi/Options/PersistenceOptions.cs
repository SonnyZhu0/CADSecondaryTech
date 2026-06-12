namespace Cad.ExternalApi.Options;

public sealed class PersistenceOptions
{
    public string ConnectionString { get; set; } = "Server=localhost;Database=CadWorkflowDb;Trusted_Connection=True;TrustServerCertificate=True;";
    public string SchemaName { get; set; } = "dbo";
    public string TableName { get; set; } = "WorkflowRecords";
}
