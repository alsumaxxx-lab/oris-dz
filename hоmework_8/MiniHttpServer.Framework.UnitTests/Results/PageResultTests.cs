using System.Net;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.UnitTests.TestSupport;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.UnitTests.Results;



file sealed class FakeTemplateRenderer : IHtmlTemplateRenderer
{
    public string ResultToReturn { get; init; } = string.Empty;
    public string? LastRequestedFilePath { get; private set; }
    public object? LastDataModel { get; private set; }

    public string RenderFromString(string htmlTemplate, object dataModel) => ResultToReturn;

    public string RenderFromFile(string filePath, object dataModel)
    {
        LastRequestedFilePath = filePath;
        LastDataModel = dataModel;
        return ResultToReturn;
    }

    public string RenderToFile(string inputFilePath, string outputFilePath, object dataModel) => ResultToReturn;
}

[TestClass]
public sealed class PageResultTests
{
    [TestMethod]
    public async Task ExecuteAsync_FakeRenderer_WritesItsOutputAsHtml()
    {
        
        var fakeRenderer = new FakeTemplateRenderer { ResultToReturn = "<p>Fake page</p>" };
        var model = new { Name = "Alex" };
        IHttpResult result = new PageResult("User/Profile.html", model, renderer: fakeRenderer);

        
        var (response, body) = await LoopbackHttp.SendAsync(
            context => result.ExecuteAsync(context.Response),
            client => client.GetAsync("/"));

        
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("text/html", response.Content.Headers.ContentType!.MediaType);
        Assert.AreEqual("<p>Fake page</p>", body);
    }

    [TestMethod]
    public async Task ExecuteAsync_PassesTemplatesRootCombinedWithRelativePath()
    {
        
        var fakeRenderer = new FakeTemplateRenderer { ResultToReturn = "ok" };
        var model = new { Name = "Alex" };
        IHttpResult result = new PageResult("User/Profile.html", model, renderer: fakeRenderer);

        
        await LoopbackHttp.SendAsync(
            context => result.ExecuteAsync(context.Response),
            client => client.GetAsync("/"));

        
        Assert.IsNotNull(fakeRenderer.LastRequestedFilePath);
        
        
        
        string normalizedPath = fakeRenderer.LastRequestedFilePath!.Replace('\\', '/');
        StringAssert.EndsWith(normalizedPath, "User/Profile.html");
        Assert.AreSame(model, fakeRenderer.LastDataModel);
    }

    [TestMethod]
    public async Task ExecuteAsync_CustomStatusCode_IsReturnedToClient()
    {
        
        var fakeRenderer = new FakeTemplateRenderer { ResultToReturn = "<p>missing</p>" };
        IHttpResult result = new PageResult("Missing.html", new { }, statusCode: 404, renderer: fakeRenderer);

        
        var (response, _) = await LoopbackHttp.SendAsync(
            context => result.ExecuteAsync(context.Response),
            client => client.GetAsync("/"));

        
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
    }
}
