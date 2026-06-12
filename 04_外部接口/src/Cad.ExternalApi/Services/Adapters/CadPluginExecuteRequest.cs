namespace Cad.ExternalApi.Services.Adapters;

public sealed class CadPluginExecuteRequest
{
    public string WorkflowType { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public string SourceSystem { get; set; } = string.Empty;
    public Dictionary<string, string> Metadata { get; set; } = new();
    public object Payload { get; set; } = new();
}
