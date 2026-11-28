using CgiEnterprise.Application.Health;
using Microsoft.AspNetCore.Mvc;

namespace CgiEnterprise.Api.Controllers;

// Thin controller: it only translates HTTP to a Use Case call and back. No business logic here.
[ApiController]
[Route("api/[controller]")]
public class HealthController(GetDatabaseHealthUseCase getDatabaseHealth) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DatabaseHealthResult>> Get(CancellationToken cancellationToken)
    {
        var result = await getDatabaseHealth.ExecuteAsync(cancellationToken);
        return result.IsHealthy ? Ok(result) : StatusCode(StatusCodes.Status503ServiceUnavailable, result);
    }
}
