using Cad.Workflow.Contracts.Enums;

namespace Cad.Workflow.Contracts.Responses;

public sealed class WorkflowStartResponse
{
    public Guid WorkflowId { get; set; }
    public WorkflowType WorkflowType { get; set; }
    public WorkflowStatus Status { get; set; }
    public string Message { get; set; } = string.Empty;
}
