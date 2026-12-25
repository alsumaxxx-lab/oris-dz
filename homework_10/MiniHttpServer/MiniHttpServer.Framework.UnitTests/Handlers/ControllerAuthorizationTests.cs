using System.Net;
using System.Reflection;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.UnitTests.TestSupport;

namespace MiniHttpServer.Framework.UnitTests.Handlers;

[HttpController("authorization-test")]
file sealed class AuthorizationTestController : BaseController
{
    [Get("public")]
    public IHttpResult Public() => Json(new { access = "public" });

    [Get("protected")]
    [Authorize]
    public IHttpResult Protected() => Json(new { access = "protected" });
}

[HttpController("class-authorization-test")]
[Authorize]
file sealed class ClassAuthorizationTestController : BaseController
{
    [Get("protected")]
    public IHttpResult Protected() => Json(new { access = "class-protected" });
}

file sealed class AuthorizationSessionStub : IUserSessionService
{
    public string CreateSession(int userId) => "valid-session";

    public int? GetUserId(string? sessionId)
        => sessionId == "valid-session" ? 1 : null;

    public void RemoveSession(string? sessionId)
    {
    }
}

[TestClass]
public sealed class ControllerAuthorizationTests
{
    private static ControllerHandler CreateHandler(IUserSessionService? sessionService)
        => new("/", Assembly.GetExecutingAssembly(), sessionService);

    [TestMethod]
    public async Task HandleRequest_WithoutAuthorizeAttribute_AllowsAnonymousAccess()
    {
        var handler = CreateHandler(null);
        var (response, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/authorization-test/public"));

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [TestMethod]
    public async Task HandleRequest_WithAuthorizeAttribute_RejectsAnonymousAccess()
    {
        var handler = CreateHandler(new AuthorizationSessionStub());
        var (response, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/authorization-test/protected"));

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task HandleRequest_WithValidSession_AllowsProtectedMethod()
    {
        var handler = CreateHandler(new AuthorizationSessionStub());
        var (response, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client =>
            {
                client.DefaultRequestHeaders.Add("Cookie", "sessionId=valid-session");
                return client.GetAsync("/authorization-test/protected");
            });

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [TestMethod]
    public async Task HandleRequest_WithUnknownSession_RejectsAccess()
    {
        var handler = CreateHandler(new AuthorizationSessionStub());
        var (response, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client =>
            {
                client.DefaultRequestHeaders.Add("Cookie", "sessionId=unknown-session");
                return client.GetAsync("/authorization-test/protected");
            });

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task HandleRequest_ClassAuthorizeAttribute_RejectsAnonymousAccess()
    {
        var handler = CreateHandler(new AuthorizationSessionStub());
        var (response, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/class-authorization-test/protected"));

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
