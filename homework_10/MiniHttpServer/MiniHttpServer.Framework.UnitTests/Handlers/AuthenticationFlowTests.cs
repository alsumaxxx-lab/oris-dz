using System.Net;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Services.Authentication;
using MiniHttpServer.Controllers;
using MiniHttpServer.Framework.UnitTests.TestSupport;

namespace MiniHttpServer.Framework.UnitTests.Handlers;

[TestClass]
public sealed class AuthenticationFlowTests
{
    [TestMethod]
    public async Task Login_CreatesSessionCookie_AndLogoutRemovesSession()
    {
        var sessionService = new UserSessionService();
        var handler = new ControllerHandler("/", typeof(AuthController).Assembly, sessionService);

        var (loginResponse, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.PostAsync("/auth/login", new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["login"] = "student",
                    ["password"] = "test123"
                })));

        Assert.AreEqual(HttpStatusCode.OK, loginResponse.StatusCode);
        Assert.IsTrue(loginResponse.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? setCookieValues));
        string cookiePair = setCookieValues!.Single().Split(';', 2)[0];
        string sessionId = cookiePair[(cookiePair.IndexOf('=') + 1)..];
        Assert.AreEqual(1, sessionService.GetUserId(sessionId));

        var (logoutResponse, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client =>
            {
                client.DefaultRequestHeaders.Add("Cookie", cookiePair);
                return client.PostAsync("/auth/logout", new FormUrlEncodedContent(new Dictionary<string, string>()));
            });

        Assert.AreEqual(HttpStatusCode.OK, logoutResponse.StatusCode);
        Assert.IsNull(sessionService.GetUserId(sessionId));
    }

    [TestMethod]
    public async Task CookieController_SetsReadsAndDeletesCookie()
    {
        var handler = new ControllerHandler("/", typeof(CookieController).Assembly);

        var (setResponse, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/cookie/set"));

        Assert.AreEqual(HttpStatusCode.OK, setResponse.StatusCode);
        Assert.IsTrue(setResponse.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? cookieValues));
        string cookiePair = cookieValues!.Single().Split(';', 2)[0];
        Assert.AreEqual("testCookie=HelloWorld", cookiePair);

        var (getResponse, getBody) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client =>
            {
                client.DefaultRequestHeaders.Add("Cookie", cookiePair);
                return client.GetAsync("/cookie/get");
            });

        Assert.AreEqual(HttpStatusCode.OK, getResponse.StatusCode);
        StringAssert.Contains(getBody, "HelloWorld");

        var (deleteResponse, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/cookie/delete"));

        Assert.AreEqual(HttpStatusCode.OK, deleteResponse.StatusCode);
        Assert.IsTrue(deleteResponse.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? deletedCookieValues));
        StringAssert.Contains(deletedCookieValues!.Single(), "testCookie=");
        StringAssert.Contains(deletedCookieValues.Single().ToLowerInvariant(), "expires=");
    }

    [TestMethod]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        var sessionService = new UserSessionService();
        var handler = new ControllerHandler("/", typeof(AuthController).Assembly, sessionService);

        var (response, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.PostAsync("/auth/login", new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["login"] = "wrong",
                    ["password"] = "wrong"
                })));

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
