using CgiEnterprise.Application.Health;
using Microsoft.AspNetCore.Mvc;

namespace CgiEnterprise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController(GetDatabaseHealthUseCase getDatabaseHealth) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DatabaseHealthResult>> Get(CancellationToken cancellationToken)
    {
        DatabaseHealthResult result = await getDatabaseHealth.ExecuteAsync(cancellationToken);
        return result.IsHealthy ? Ok(result) : StatusCode(StatusCodes.Status503ServiceUnavailable, result);
    }
}
