using System.Globalization;
using System.Net;
using System.Text;
using Bunit;
using LeaveManager.Web.SystemStatus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace LeaveManager.Web.Tests.SystemStatus;

public sealed class SystemStatusPanelTests : IDisposable
{
    private const string Checking = "Sistem durumu kontrol ediliyor…";
    private const string Unreachable = "Sunucuya ulaşılamadı. Lütfen daha sonra tekrar deneyin.";

    private readonly BunitContext _context = new();
    private readonly FakeTimeProvider _time = new();

    public SystemStatusPanelTests()
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("tr-TR");
    }

    public void Dispose() => _context.Dispose();

    // AC-3
    [Fact]
    public void Render_BeforeResponse_ShowsCheckingInStatusRegion()
    {
        var pending = new TaskCompletionSource<HttpResponseMessage>();

        var panel = Render((_, _) => pending.Task);

        Assert.Equal(Checking, panel.Find("[role=status]").TextContent.Trim());
        pending.SetCanceled(Xunit.TestContext.Current.CancellationToken);
    }

    // AC-4
    [Fact]
    public void Render_DatabaseReachable_ShowsWorkingAndVersion()
    {
        var panel = Render(Json("""{"database":"Reachable","version":"0.1.0"}"""));

        panel.WaitForAssertion(() =>
        {
            var status = panel.Find("[role=status]").TextContent;
            Assert.Contains("Sistem çalışıyor — veritabanı erişilebilir.", status, StringComparison.Ordinal);
            Assert.Contains("0.1.0", status, StringComparison.Ordinal);
        });
    }

    // AC-5
    [Fact]
    public void Render_DatabaseUnreachable_ShowsDatabaseMessage()
    {
        var panel = Render(Json("""{"database":"Unreachable","version":"0.1.0"}"""));

        panel.WaitForAssertion(() =>
            Assert.Equal("Sunucu çalışıyor ancak veritabanına erişilemiyor.", panel.Find("[role=status]").TextContent.Trim()));
    }

    // AC-6: no connection, an error status, a body that is not JSON, a value the client does not know
    [Theory]
    [InlineData("network")]
    [InlineData("server-error")]
    [InlineData("not-json")]
    [InlineData("unknown-value")]
    public void Render_ServerFailure_ShowsUnreachableMessage(string failure)
    {
        const string raw = "raw-response-marker";
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> respond = failure switch
        {
            "network" => (_, _) => throw new HttpRequestException(raw),
            "server-error" => Json($$"""{"title":"{{raw}}"}""", HttpStatusCode.InternalServerError),
            "not-json" => Json($"<html>{raw}</html>"),
            _ => Json($$"""{"database":"{{raw}}","version":"0.1.0"}"""),
        };

        var panel = Render(respond);

        panel.WaitForAssertion(() => Assert.Equal(Unreachable, panel.Find("[role=status]").TextContent.Trim()));
        Assert.DoesNotContain(raw, panel.Markup, StringComparison.Ordinal);
    }

    // AC-6: no answer within 10 seconds
    [Fact]
    public void Render_NoResponseIn10Seconds_ShowsUnreachableMessage()
    {
        var panel = Render(async (_, cancellationToken) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            throw new InvalidOperationException("unreachable");
        });

        _time.Advance(SystemStatusClient.Timeout - TimeSpan.FromMilliseconds(1));
        Assert.Equal(Checking, panel.Find("[role=status]").TextContent.Trim());

        _time.Advance(TimeSpan.FromMilliseconds(1));
        panel.WaitForAssertion(() => Assert.Equal(Unreachable, panel.Find("[role=status]").TextContent.Trim()));
    }

    private IRenderedComponent<SystemStatusPanel> Render(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> respond)
    {
        var http = new HttpClient(new StubHttpHandler(respond)) { BaseAddress = new Uri("http://api.test/") };
        _context.Services.AddSingleton(new SystemStatusClient(http, _time));
        return _context.Render<SystemStatusPanel>();
    }

    private static Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Json(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        (_, _) => Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") });
}
