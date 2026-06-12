using Cad.Workflow.Contracts.Enums;
using Cad.Workflow.Contracts.Requests;
using Cad.Workflow.Contracts.Responses;

namespace Cad.ExternalApi.Services;

public sealed class WorkflowOrchestrator : IWorkflowOrchestrator
{
    private readonly IWorkflowStore _store;
    private readonly ICadExecutionGateway _cadExecutionGateway;
    private readonly IIntegrationNotifier _integrationNotifier;

    public WorkflowOrchestrator(IWorkflowStore store, ICadExecutionGateway cadExecutionGateway, IIntegrationNotifier integrationNotifier)
    {
        _store = store;
        _cadExecutionGateway = cadExecutionGateway;
        _integrationNotifier = integrationNotifier;
    }

    public Task<WorkflowStartResponse> StartParametricModelingAsync(ParametricModelingRequest request, CancellationToken cancellationToken)
        => StartAsync(WorkflowType.ParametricModeling, request.CorrelationId, request.SourceSystem, () => _cadExecutionGateway.RunParametricModelingAsync(request, cancellationToken), cancellationToken);

    public Task<WorkflowStartResponse> StartAutoDrawingAsync(AutoDrawingRequest request, CancellationToken cancellationToken)
        => StartAsync(WorkflowType.AutoDrawing, request.CorrelationId, request.SourceSystem, () => _cadExecutionGateway.RunAutoDrawingAsync(request, cancellationToken), cancellationToken);

    public Task<WorkflowStartResponse> StartBomManagementAsync(BomManagementRequest request, CancellationToken cancellationToken)
        => StartAsync(WorkflowType.BomManagement, request.CorrelationId, request.SourceSystem, () => _cadExecutionGateway.RunBomManagementAsync(request, cancellationToken), cancellationToken);

    public async Task<WorkflowQueryResponse?> QueryAsync(Guid workflowId, CancellationToken cancellationToken)
    {
        var record = await _store.GetAsync(workflowId, cancellationToken);
        if (record is null)
        {
            return null;
        }

        return new WorkflowQueryResponse
        {
            WorkflowId = record.WorkflowId,
            WorkflowType = record.WorkflowType,
            Status = record.Status,
            CreatedAt = record.CreatedAt,
            CompletedAt = record.CompletedAt,
            CorrelationId = record.CorrelationId,
            SourceSystem = record.SourceSystem,
            Message = record.Message,
            Outputs = new Dictionary<string, string>(record.Outputs)
        };
    }

    private async Task<WorkflowStartResponse> StartAsync(
        WorkflowType type,
        string correlationId,
        string sourceSystem,
        Func<Task<Dictionary<string, string>>> action,
        CancellationToken cancellationToken)
    {
        var workflowId = Guid.NewGuid();
        var record = new WorkflowRecord
        {
            WorkflowId = workflowId,
            WorkflowType = type,
            CorrelationId = correlationId,
            SourceSystem = sourceSystem,
            Status = WorkflowStatus.Running,
            Message = "Workflow started."
        };

        await _store.AddAsync(record, cancellationToken);

        try
        {
            var outputs = await action();
            foreach (var kv in outputs)
            {
                record.Outputs[kv.Key] = kv.Value;
            }

            record.Status = WorkflowStatus.Succeeded;
            record.CompletedAt = DateTimeOffset.UtcNow;
            record.Message = "Workflow succeeded.";
            await _store.UpdateAsync(record, cancellationToken);

            var callback = new CallbackPayload
            {
                WorkflowId = record.WorkflowId,
                WorkflowType = record.WorkflowType,
                Status = record.Status,
                CorrelationId = record.CorrelationId,
                Message = record.Message,
                Outputs = new Dictionary<string, string>(record.Outputs)
            };

            await _integrationNotifier.NotifyMesAsync(callback, cancellationToken);
            await _integrationNotifier.NotifyErpAsync(callback, cancellationToken);
        }
        catch (Exception ex)
        {
            record.Status = WorkflowStatus.Failed;
            record.CompletedAt = DateTimeOffset.UtcNow;
            record.Message = ex.Message;
            await _store.UpdateAsync(record, cancellationToken);

            var callback = new CallbackPayload
            {
                WorkflowId = record.WorkflowId,
                WorkflowType = record.WorkflowType,
                Status = record.Status,
                CorrelationId = record.CorrelationId,
                Message = record.Message,
                Outputs = new Dictionary<string, string>(record.Outputs)
            };

            await _integrationNotifier.NotifyMesAsync(callback, cancellationToken);
            await _integrationNotifier.NotifyErpAsync(callback, cancellationToken);
        }

        return new WorkflowStartResponse
        {
            WorkflowId = record.WorkflowId,
            WorkflowType = record.WorkflowType,
            Status = record.Status,
            Message = record.Message
        };
    }
}
