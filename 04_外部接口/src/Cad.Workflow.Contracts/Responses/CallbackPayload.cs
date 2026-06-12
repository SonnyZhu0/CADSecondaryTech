using Cad.Workflow.Contracts.Enums;

namespace Cad.Workflow.Contracts.Responses;

public sealed class CallbackPayload
{
    public Guid WorkflowId { get; set; }
    public WorkflowType WorkflowType { get; set; }
    public WorkflowStatus Status { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, string> Outputs { get; set; } = new();
}
