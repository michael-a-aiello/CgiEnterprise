using CgiEnterprise.Application.Health;
using CgiEnterprise.UnitTests.Fakes;

namespace CgiEnterprise.UnitTests.Application.Health;

public class GetDatabaseHealthUseCaseTests
{
    [Fact]
    public async Task Execute_ReturnsCheckerResult()
    {
        var checker = new FakeDatabaseHealthChecker { Result = new DatabaseHealthResult(true, "k2cosd") };
        var useCase = new GetDatabaseHealthUseCase(checker);

        DatabaseHealthResult result = await useCase.ExecuteAsync(CancellationToken.None);

        Assert.True(result.IsHealthy);
        Assert.Equal("k2cosd", result.DatabaseName);
    }

    [Fact]
    public async Task Execute_ForwardsCancellationToken()
    {
        var checker = new FakeDatabaseHealthChecker();
        var useCase = new GetDatabaseHealthUseCase(checker);
        using var cts = new CancellationTokenSource();

        await useCase.ExecuteAsync(cts.Token);

        Assert.Equal(cts.Token, checker.LastCancellationToken);
    }

    [Fact]
    public async Task Execute_ReturnsUnhealthy_WhenCheckerReportsFailure()
    {
        var checker = new FakeDatabaseHealthChecker { Result = new DatabaseHealthResult(false, "k2cosd") };
        var useCase = new GetDatabaseHealthUseCase(checker);

        DatabaseHealthResult result = await useCase.ExecuteAsync(CancellationToken.None);

        Assert.False(result.IsHealthy);
    }
}
