using Cad.Workflow.Contracts.Requests;
using Cad.Workflow.Contracts.Responses;

namespace Cad.ExternalApi.Services;

public interface IWorkflowOrchestrator
{
    Task<WorkflowStartResponse> StartParametricModelingAsync(ParametricModelingRequest request, CancellationToken cancellationToken);
    Task<WorkflowStartResponse> StartAutoDrawingAsync(AutoDrawingRequest request, CancellationToken cancellationToken);
    Task<WorkflowStartResponse> StartBomManagementAsync(BomManagementRequest request, CancellationToken cancellationToken);
    Task<WorkflowQueryResponse?> QueryAsync(Guid workflowId, CancellationToken cancellationToken);
}
