using Cad.Workflow.Contracts.Requests;

namespace Cad.ExternalApi.Services;

public interface ICadExecutionGateway
{
    Task<Dictionary<string, string>> RunParametricModelingAsync(ParametricModelingRequest request, CancellationToken cancellationToken);
    Task<Dictionary<string, string>> RunAutoDrawingAsync(AutoDrawingRequest request, CancellationToken cancellationToken);
    Task<Dictionary<string, string>> RunBomManagementAsync(BomManagementRequest request, CancellationToken cancellationToken);
}
