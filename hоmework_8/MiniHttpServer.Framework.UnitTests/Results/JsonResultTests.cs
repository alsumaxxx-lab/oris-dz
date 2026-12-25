using System.Net;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.UnitTests.TestSupport;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public sealed class JsonResultTests
{
    [TestMethod]
    public async Task ExecuteAsync_ObjectData_SerializesToJsonContentType()
    {
        
        IHttpResult result = new JsonResult(new { success = true, message = "ok" });

        
        var (response, body) = await LoopbackHttp.SendAsync(
            context => result.ExecuteAsync(context.Response),
            client => client.GetAsync("/"));

        
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("application/json", response.Content.Headers.ContentType!.MediaType);
        StringAssert.Contains(body, "\"success\":true");
        StringAssert.Contains(body, "\"message\":\"ok\"");
    }

    [TestMethod]
    public async Task ExecuteAsync_CustomStatusCode_IsReturnedToClient()
    {
        
        IHttpResult result = new JsonResult(new { error = "bad request" }, statusCode: 400);

        
        var (response, body) = await LoopbackHttp.SendAsync(
            context => result.ExecuteAsync(context.Response),
            client => client.GetAsync("/"));

        
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        StringAssert.Contains(body, "\"error\":\"bad request\"");
    }

    [TestMethod]
    public async Task ExecuteAsync_NullData_WritesJsonNull()
    {
        
        IHttpResult result = new JsonResult(null);

        
        var (_, body) = await LoopbackHttp.SendAsync(
            context => result.ExecuteAsync(context.Response),
            client => client.GetAsync("/"));

        
        Assert.AreEqual("null", body);
    }
}
