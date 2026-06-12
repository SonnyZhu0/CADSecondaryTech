namespace Cad.ExternalApi.Services;

public interface IWorkflowStore
{
    Task AddAsync(WorkflowRecord record, CancellationToken cancellationToken);
    Task<WorkflowRecord?> GetAsync(Guid workflowId, CancellationToken cancellationToken);
    Task UpdateAsync(WorkflowRecord record, CancellationToken cancellationToken);
}
