using System.Security.Claims;
using CgiEnterprise.Api.Logging;
using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace CgiEnterprise.UnitTests.Logging;

public class CorrelationLogMiddlewareTests
{
    private sealed class CaptureSink : ILogEventSink
    {
        public List<LogEvent> Events { get; } = [];

        public void Emit(LogEvent logEvent) => Events.Add(logEvent);
    }

    private static (Logger Logger, CaptureSink Sink) CreateLogger()
    {
        CaptureSink sink = new CaptureSink();
        Logger logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Sink(sink)
            .CreateLogger();
        return (logger, sink);
    }

    private static string? Property(LogEvent logEvent, string name) =>
        logEvent.Properties.TryGetValue(name, out LogEventPropertyValue? value)
            ? value.ToString().Trim('"')
            : null;

    [Fact]
    public async Task InvokeAsync_AddsRequestIdAndAnonymousUserId_ForAnonymousRequest()
    {
        (Logger logger, CaptureSink sink) = CreateLogger();
        DefaultHttpContext context = new DefaultHttpContext { TraceIdentifier = "req-123" };

        CorrelationLogMiddleware middleware = new CorrelationLogMiddleware(_ =>
        {
            logger.Information("inside request");
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context);

        LogEvent logEvent = Assert.Single(sink.Events);
        Assert.Equal("req-123", Property(logEvent, "RequestId"));
        Assert.Equal("anonymous", Property(logEvent, "UserId"));
    }

    [Fact]
    public async Task InvokeAsync_AddsAuthenticatedUserId()
    {
        (Logger logger, CaptureSink sink) = CreateLogger();
        DefaultHttpContext context = new DefaultHttpContext { TraceIdentifier = "req-456" };
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "user-42")], "test"));

        CorrelationLogMiddleware middleware = new CorrelationLogMiddleware(_ =>
        {
            logger.Information("inside request");
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context);

        LogEvent logEvent = Assert.Single(sink.Events);
        Assert.Equal("req-456", Property(logEvent, "RequestId"));
        Assert.Equal("user-42", Property(logEvent, "UserId"));
    }

    [Fact]
    public async Task InvokeAsync_RemovesProperties_AfterRequestCompletes()
    {
        (Logger logger, CaptureSink sink) = CreateLogger();
        DefaultHttpContext context = new DefaultHttpContext { TraceIdentifier = "req-789" };

        CorrelationLogMiddleware middleware = new CorrelationLogMiddleware(_ => Task.CompletedTask);

        await middleware.InvokeAsync(context);
        logger.Information("after request");

        LogEvent logEvent = Assert.Single(sink.Events);
        Assert.Null(Property(logEvent, "RequestId"));
        Assert.Null(Property(logEvent, "UserId"));
    }

    [Fact]
    public async Task InvokeAsync_CallsNextDelegate()
    {
        DefaultHttpContext context = new DefaultHttpContext();
        bool called = false;

        CorrelationLogMiddleware middleware = new CorrelationLogMiddleware(_ =>
        {
            called = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context);

        Assert.True(called);
    }
}
