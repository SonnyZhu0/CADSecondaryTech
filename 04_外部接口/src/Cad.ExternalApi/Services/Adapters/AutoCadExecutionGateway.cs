using Cad.ExternalApi.Options;
using Cad.Workflow.Contracts.Requests;
using Microsoft.Extensions.Options;

namespace Cad.ExternalApi.Services.Adapters;

public sealed class AutoCadExecutionGateway : ExternalCadExecutionGatewayBase
{
    private readonly CadExecutionOptions _options;

    public AutoCadExecutionGateway(HttpClient httpClient, IOptions<CadExecutionOptions> options)
        : base(httpClient, options)
    {
        _options = options.Value;
    }

    public Task<Dictionary<string, string>> RunParametricModelingAsync(ParametricModelingRequest request, CancellationToken cancellationToken)
        => ExecuteAsync(_options.AutoCadApiBaseUrl, BuildRequest("ParametricModeling", request), cancellationToken);

    public Task<Dictionary<string, string>> RunAutoDrawingAsync(AutoDrawingRequest request, CancellationToken cancellationToken)
        => ExecuteAsync(_options.AutoCadApiBaseUrl, BuildRequest("AutoDrawing", request), cancellationToken);

    public Task<Dictionary<string, string>> RunBomManagementAsync(BomManagementRequest request, CancellationToken cancellationToken)
        => ExecuteAsync(_options.AutoCadApiBaseUrl, BuildRequest("BomManagement", request), cancellationToken);

    private static CadPluginExecuteRequest BuildRequest(string workflowType, WorkflowRequestBase request)
    {
        return new CadPluginExecuteRequest
        {
            WorkflowType = workflowType,
            CorrelationId = request.CorrelationId,
            SourceSystem = request.SourceSystem,
            Metadata = request.Metadata,
            Payload = request
        };
    }
}
