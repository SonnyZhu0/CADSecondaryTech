using Cad.Workflow.Contracts.Enums;

namespace Cad.ExternalApi.Services;

public sealed class WorkflowRecord
{
    public Guid WorkflowId { get; init; }
    public WorkflowType WorkflowType { get; init; }
    public WorkflowStatus Status { get; set; } = WorkflowStatus.Pending;
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAt { get; set; }
    public string CorrelationId { get; init; } = string.Empty;
    public string SourceSystem { get; init; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, string> Outputs { get; } = new();
}
