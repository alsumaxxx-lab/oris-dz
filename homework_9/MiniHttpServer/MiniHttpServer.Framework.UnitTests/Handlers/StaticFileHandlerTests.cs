using System.Net;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Framework.UnitTests.TestSupport;

namespace MiniHttpServer.Framework.UnitTests.Handlers;



file sealed class SuccessorStub : Handler
{
    public bool WasCalled { get; private set; }

    public SuccessorStub(string requestPrefix) : base(requestPrefix)
    {
    }

    public override async Task HandleRequest(HttpListenerContext context)
    {
        WasCalled = true;
        await SendTextAsync(context.Response, 200, "from-successor");
    }
}




[TestClass]
[DoNotParallelize]
public sealed class StaticFileHandlerTests
{
    private static string originalDirectory = string.Empty;
    private static string testRoot = string.Empty;

    [ClassInitialize]
    public static void ClassSetup(TestContext _)
    {
        originalDirectory = Environment.CurrentDirectory;
        testRoot = Path.Combine(Path.GetTempPath(), "framework-static-tests-" + Guid.NewGuid());

        string staticDir = Path.Combine(testRoot, "static");
        Directory.CreateDirectory(staticDir);

        File.WriteAllText(Path.Combine(staticDir, "index.html"), "<h1>index</h1>");
        File.WriteAllText(Path.Combine(staticDir, "style.css"), "body { color: red; }");

        Environment.CurrentDirectory = testRoot;
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        Environment.CurrentDirectory = originalDirectory;
        try { Directory.Delete(testRoot, recursive: true); }
        catch { /* best effort */ }
    }

    [TestMethod]
    public async Task HandleRequest_RootPath_ReturnsIndexHtml()
    {
        
        var handler = new StaticFileHandler("/");

        
        var (response, body) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/"));

        
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("<h1>index</h1>", body);
    }

    [TestMethod]
    public async Task HandleRequest_CssFile_ReturnsCssContentType()
    {
        
        var handler = new StaticFileHandler("/");

        
        var (response, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/style.css"));

        
        Assert.AreEqual("text/css", response.Content.Headers.ContentType!.MediaType);
    }

    [TestMethod]
    public async Task HandleRequest_UnknownFile_PassesRequestToSuccessor()
    {
        
        var successor = new SuccessorStub("/");
        var handler = new StaticFileHandler("/") { Successor = successor };

        
        var (_, body) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/missing.html"));

        
        Assert.IsTrue(successor.WasCalled);
        Assert.AreEqual("from-successor", body);
    }
}
