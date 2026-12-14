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
        FakeDatabaseHealthChecker checker = new FakeDatabaseHealthChecker { Result = new DatabaseHealthResult(true, "k2cosd") };
        HealthController controller = new HealthController(new GetDatabaseHealthUseCase(checker));

        ActionResult<DatabaseHealthResult> response = await controller.Get(CancellationToken.None);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(new DatabaseHealthResult(true, "k2cosd"), ok.Value);
    }

    [Fact]
    public async Task Get_Returns503_WhenDatabaseIsUnhealthy()
    {
        FakeDatabaseHealthChecker checker = new FakeDatabaseHealthChecker { Result = new DatabaseHealthResult(false, "k2cosd") };
        HealthController controller = new HealthController(new GetDatabaseHealthUseCase(checker));

        ActionResult<DatabaseHealthResult> response = await controller.Get(CancellationToken.None);

        ObjectResult result = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, result.StatusCode);
    }
}
