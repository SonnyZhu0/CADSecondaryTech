using Cad.Workflow.Contracts.Responses;

namespace Cad.ExternalApi.Services;

public interface IIntegrationNotifier
{
    Task NotifyMesAsync(CallbackPayload payload, CancellationToken cancellationToken);
    Task NotifyErpAsync(CallbackPayload payload, CancellationToken cancellationToken);
}
