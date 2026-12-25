using System.Net;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Framework.UnitTests.TestSupport;

namespace MiniHttpServer.Framework.UnitTests.Handlers;

[TestClass]
[DoNotParallelize]
public sealed class NotFoundHandlerTests
{
    private static string originalDirectory = string.Empty;
    private static string testRoot = string.Empty;

    [ClassInitialize]
    public static void ClassSetup(TestContext _)
    {
        originalDirectory = Environment.CurrentDirectory;
        testRoot = Path.Combine(Path.GetTempPath(), "framework-notfound-tests-" + Guid.NewGuid());
        Directory.CreateDirectory(Path.Combine(testRoot, "static"));
        Environment.CurrentDirectory = testRoot;
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        Environment.CurrentDirectory = originalDirectory;
        try { Directory.Delete(testRoot, recursive: true); }
        catch { /* best effort */ }
    }

    [TestCleanup]
    public void RemoveCustomPageIfAny()
    {
        string path = Path.Combine(testRoot, "static", "404.html");
        if (File.Exists(path))
            File.Delete(path);
    }

    [TestMethod]
    public async Task HandleRequest_NoCustomPage_ReturnsPlainTextNotFound()
    {
        
        var handler = new NotFoundHandler("/");

        
        var (response, body) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/anything"));

        
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual("404 Not Found", body);
    }

    [TestMethod]
    public async Task HandleRequest_CustomPageExists_ReturnsItsContent()
    {
        
        File.WriteAllText(Path.Combine(testRoot, "static", "404.html"), "<h1>не туда</h1>");
        var handler = new NotFoundHandler("/");

        
        var (response, body) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/anything"));

        
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual("<h1>не туда</h1>", body);
    }
}
