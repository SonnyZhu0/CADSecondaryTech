namespace Cad.Workflow.Contracts.Requests;

public sealed class BomManagementRequest : WorkflowRequestBase
{
    public string AssemblyFilePath { get; set; } = string.Empty;
    public string BomTemplateCode { get; set; } = string.Empty;
    public bool ExpandAllLevels { get; set; } = true;
    public bool SyncToErp { get; set; } = true;
    public bool ExportExcel { get; set; } = true;
}
