namespace Cad.ExternalApi.Services.Adapters;

public sealed class CadPluginExecuteResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, string> Outputs { get; set; } = new();
}
