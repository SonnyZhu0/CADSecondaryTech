namespace Cad.ExternalApi.Services;

public interface IWorkflowStoreInitializer
{
    Task EnsureCreatedAsync(CancellationToken cancellationToken);
}
