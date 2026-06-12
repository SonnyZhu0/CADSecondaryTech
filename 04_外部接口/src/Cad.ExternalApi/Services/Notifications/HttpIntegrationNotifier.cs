using System.Net.Http.Json;
using Cad.ExternalApi.Options;
using Cad.Workflow.Contracts.Responses;
using Microsoft.Extensions.Options;

namespace Cad.ExternalApi.Services.Notifications;

public sealed class HttpIntegrationNotifier : IIntegrationNotifier
{
    private readonly HttpClient _httpClient;
    private readonly IntegrationOptions _options;
    private readonly ILogger<HttpIntegrationNotifier> _logger;

    public HttpIntegrationNotifier(HttpClient httpClient, IOptions<IntegrationOptions> options, ILogger<HttpIntegrationNotifier> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
        _httpClient.Timeout = TimeSpan.FromSeconds(Math.Max(5, _options.RequestTimeoutSeconds));
    }

    public Task NotifyMesAsync(CallbackPayload payload, CancellationToken cancellationToken)
        => PostAsync(_options.MesBaseUrl, payload, "MES", cancellationToken);

    public Task NotifyErpAsync(CallbackPayload payload, CancellationToken cancellationToken)
        => PostAsync(_options.ErpBaseUrl, payload, "ERP", cancellationToken);

    private async Task PostAsync(string baseUrl, CallbackPayload payload, string targetSystem, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            _logger.LogWarning("{System} callback base url is empty.", targetSystem);
            return;
        }

        try
        {
            var callbackUrl = new Uri(new Uri(baseUrl), "workflow-callback");
            using var request = new HttpRequestMessage(HttpMethod.Post, callbackUrl)
            {
                Content = JsonContent.Create(payload)
            };
            request.Headers.Add("X-API-KEY", _options.ApiKey);

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("{System} callback failed with status code {StatusCode}.", targetSystem, (int)response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{System} callback threw exception.", targetSystem);
        }
    }
}
