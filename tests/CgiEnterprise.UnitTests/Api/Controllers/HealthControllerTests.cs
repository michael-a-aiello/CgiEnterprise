using CgiEnterprise.Api.Controllers;
using CgiEnterprise.Application.Health;
using CgiEnterprise.UnitTests.Fakes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CgiEnterprise.UnitTests.Api.Controllers;

public class HealthControllerTests
{
    [Fact]
    public async Task Get_Returns200_WhenDatabaseIsHealthy()
    {
        var checker = new FakeDatabaseHealthChecker { Result = new DatabaseHealthResult(true, "k2cosd") };
        var controller = new HealthController(new GetDatabaseHealthUseCase(checker));

        ActionResult<DatabaseHealthResult> response = await controller.Get(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(new DatabaseHealthResult(true, "k2cosd"), ok.Value);
    }

    [Fact]
    public async Task Get_Returns503_WhenDatabaseIsUnhealthy()
    {
        var checker = new FakeDatabaseHealthChecker { Result = new DatabaseHealthResult(false, "k2cosd") };
        var controller = new HealthController(new GetDatabaseHealthUseCase(checker));

        ActionResult<DatabaseHealthResult> response = await controller.Get(CancellationToken.None);

        var result = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, result.StatusCode);
    }
}
