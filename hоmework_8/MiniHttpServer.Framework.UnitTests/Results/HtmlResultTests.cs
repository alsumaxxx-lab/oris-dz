using System.Net;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.UnitTests.TestSupport;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public sealed class HtmlResultTests
{
    [TestMethod]
    public async Task ExecuteAsync_DefaultStatusCode_WritesHtmlContentTypeAndBody()
    {
        
        IHttpResult result = new HtmlResult("<h1>Hello</h1>");

        
        var (response, body) = await LoopbackHttp.SendAsync(
            context => result.ExecuteAsync(context.Response),
            client => client.GetAsync("/"));

        
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("text/html", response.Content.Headers.ContentType!.MediaType);
        Assert.AreEqual("<h1>Hello</h1>", body);
    }

    [TestMethod]
    public async Task ExecuteAsync_CustomStatusCode_IsReturnedToClient()
    {
        
        IHttpResult result = new HtmlResult("<h1>Oops</h1>", statusCode: 404);

        
        var (response, body) = await LoopbackHttp.SendAsync(
            context => result.ExecuteAsync(context.Response),
            client => client.GetAsync("/"));

        
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual("<h1>Oops</h1>", body);
    }
}
