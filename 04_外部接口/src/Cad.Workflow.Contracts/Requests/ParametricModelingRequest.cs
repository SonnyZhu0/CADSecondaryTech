namespace Cad.Workflow.Contracts.Requests;

public sealed class ParametricModelingRequest : WorkflowRequestBase
{
    public string TemplateCode { get; set; } = string.Empty;
    public string OutputPartName { get; set; } = string.Empty;
    public Dictionary<string, string> Parameters { get; set; } = new();
    public bool GenerateAssembly { get; set; }
    public bool PublishToPdm { get; set; } = true;
}
