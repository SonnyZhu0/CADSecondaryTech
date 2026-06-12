namespace Cad.Workflow.Contracts.Requests;

public abstract class WorkflowRequestBase
{
    public string SourceSystem { get; set; } = "MES";
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString("N");
    public string ProductCode { get; set; } = string.Empty;
    public string ProductRevision { get; set; } = "A";
    public string RequestedBy { get; set; } = string.Empty;
    public Dictionary<string, string> Metadata { get; set; } = new();
}
