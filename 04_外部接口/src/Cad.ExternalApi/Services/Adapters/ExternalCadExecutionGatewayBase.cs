using System.Net.Http.Json;
using Cad.ExternalApi.Options;
using Microsoft.Extensions.Options;

namespace Cad.ExternalApi.Services.Adapters;

public abstract class ExternalCadExecutionGatewayBase
{
    private readonly HttpClient _httpClient;
    private readonly CadExecutionOptions _options;

    protected ExternalCadExecutionGatewayBase(HttpClient httpClient, IOptions<CadExecutionOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _httpClient.Timeout = TimeSpan.FromSeconds(Math.Max(10, _options.RequestTimeoutSeconds));
    }

    protected async Task<Dictionary<string, string>> ExecuteAsync(string baseUrl, CadPluginExecuteRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException("CAD adapter baseUrl is not configured.");
        }

        var endpoint = new Uri(new Uri(baseUrl), _options.PluginApiPath.TrimStart('/'));
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = JsonContent.Create(request)
        };

        if (!string.IsNullOrWhiteSpace(_options.CadApiKey))
        {
            httpRequest.Headers.Add(_options.CadApiKeyHeaderName, _options.CadApiKey);
        }

        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"CAD adapter call failed: {(int)response.StatusCode} {response.ReasonPhrase}");
        }

        var payload = await response.Content.ReadFromJsonAsync<CadPluginExecuteResponse>(cancellationToken);
        if (payload is null)
        {
            throw new InvalidOperationException("CAD adapter returned empty payload.");
        }

        if (!payload.Success)
        {
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(payload.Message) ? "CAD adapter execution failed." : payload.Message);
        }

        return payload.Outputs;
    }
}
