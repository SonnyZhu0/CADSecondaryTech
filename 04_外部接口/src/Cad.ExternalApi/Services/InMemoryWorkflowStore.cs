using System.Collections.Concurrent;

namespace Cad.ExternalApi.Services;

public sealed class InMemoryWorkflowStore : IWorkflowStore
{
    private readonly ConcurrentDictionary<Guid, WorkflowRecord> _records = new();

    public void Add(WorkflowRecord record) => _records[record.WorkflowId] = record;

    public WorkflowRecord? Get(Guid workflowId) => _records.TryGetValue(workflowId, out var record) ? record : null;

    public void Update(WorkflowRecord record) => _records[record.WorkflowId] = record;
}
