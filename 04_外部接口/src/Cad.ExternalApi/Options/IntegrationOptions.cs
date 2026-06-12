namespace Cad.ExternalApi.Options;

public sealed class IntegrationOptions
{
    public string MesBaseUrl { get; set; } = string.Empty;
    public string ErpBaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public int RequestTimeoutSeconds { get; set; } = 60;
}
