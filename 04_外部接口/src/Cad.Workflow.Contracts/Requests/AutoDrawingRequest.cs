namespace Cad.Workflow.Contracts.Requests;

public sealed class AutoDrawingRequest : WorkflowRequestBase
{
    public string ModelFilePath { get; set; } = string.Empty;
    public string DrawingTemplateCode { get; set; } = string.Empty;
    public List<string> ViewCodes { get; set; } = new();
    public bool ExportPdf { get; set; } = true;
    public bool ExportDxf { get; set; }
}
