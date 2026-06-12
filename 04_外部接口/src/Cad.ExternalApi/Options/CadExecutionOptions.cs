namespace Cad.ExternalApi.Options;

public sealed class CadExecutionOptions
{
    public string Provider { get; set; } = "AutoCAD";
    public string WorkspaceRoot { get; set; } = string.Empty;
    public bool EnableDryRun { get; set; }
    public string AutoCadApiBaseUrl { get; set; } = "http://localhost:5101";
    public string SolidWorksApiBaseUrl { get; set; } = "http://localhost:5201";
    public string PluginApiPath { get; set; } = "/api/plugin/workflow/execute";
    public string CadApiKeyHeaderName { get; set; } = "X-PLUGIN-KEY";
    public string CadApiKey { get; set; } = "replace-with-plugin-key";
    public int RequestTimeoutSeconds { get; set; } = 120;
}
