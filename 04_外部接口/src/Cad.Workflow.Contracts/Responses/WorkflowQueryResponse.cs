using Cad.Workflow.Contracts.Enums;

namespace Cad.Workflow.Contracts.Responses;

public sealed class WorkflowQueryResponse
{
    public Guid WorkflowId { get; set; }
    public WorkflowType WorkflowType { get; set; }
    public WorkflowStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string SourceSystem { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, string> Outputs { get; set; } = new();
}
