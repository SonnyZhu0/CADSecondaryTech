using Cad.Workflow.Contracts.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Cad.ExternalApi.Controllers;

[ApiController]
[Route("api/integration")]
public sealed class IntegrationController : ControllerBase
{
    private readonly ILogger<IntegrationController> _logger;

    public IntegrationController(ILogger<IntegrationController> logger)
    {
        _logger = logger;
    }

    [HttpPost("mes/callback")]
    public IActionResult ReceiveMesCallback([FromBody] CallbackPayload payload)
    {
        _logger.LogInformation("Received MES callback for workflow {WorkflowId}, status {Status}.", payload.WorkflowId, payload.Status);
        return Ok(new { code = "OK", message = "MES callback received." });
    }

    [HttpPost("erp/callback")]
    public IActionResult ReceiveErpCallback([FromBody] CallbackPayload payload)
    {
        _logger.LogInformation("Received ERP callback for workflow {WorkflowId}, status {Status}.", payload.WorkflowId, payload.Status);
        return Ok(new { code = "OK", message = "ERP callback received." });
    }
}
