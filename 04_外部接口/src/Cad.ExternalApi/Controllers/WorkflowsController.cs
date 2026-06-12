using Cad.ExternalApi.Services;
using Cad.Workflow.Contracts.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Cad.ExternalApi.Controllers;

[ApiController]
[Route("api/workflows")]
public sealed class WorkflowsController : ControllerBase
{
    private readonly IWorkflowOrchestrator _orchestrator;

    public WorkflowsController(IWorkflowOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpPost("parametric-modeling")]
    public async Task<IActionResult> StartParametricModeling([FromBody] ParametricModelingRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.TemplateCode) || string.IsNullOrWhiteSpace(request.OutputPartName))
        {
            return BadRequest(new { code = "INVALID_REQUEST", message = "TemplateCode and OutputPartName are required." });
        }

        var response = await _orchestrator.StartParametricModelingAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpPost("auto-drawing")]
    public async Task<IActionResult> StartAutoDrawing([FromBody] AutoDrawingRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ModelFilePath) || string.IsNullOrWhiteSpace(request.DrawingTemplateCode))
        {
            return BadRequest(new { code = "INVALID_REQUEST", message = "ModelFilePath and DrawingTemplateCode are required." });
        }

        var response = await _orchestrator.StartAutoDrawingAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpPost("bom-management")]
    public async Task<IActionResult> StartBomManagement([FromBody] BomManagementRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.AssemblyFilePath) || string.IsNullOrWhiteSpace(request.BomTemplateCode))
        {
            return BadRequest(new { code = "INVALID_REQUEST", message = "AssemblyFilePath and BomTemplateCode are required." });
        }

        var response = await _orchestrator.StartBomManagementAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{workflowId:guid}")]
    public async Task<IActionResult> QueryWorkflow([FromRoute] Guid workflowId, CancellationToken cancellationToken)
    {
        var response = await _orchestrator.QueryAsync(workflowId, cancellationToken);
        return response is null ? NotFound(new { code = "NOT_FOUND", message = "Workflow not found." }) : Ok(response);
    }
}
