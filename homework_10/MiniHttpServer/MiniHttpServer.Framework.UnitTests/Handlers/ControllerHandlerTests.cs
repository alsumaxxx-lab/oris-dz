using System.Net;
using System.Reflection;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.UnitTests.TestSupport;

namespace MiniHttpServer.Framework.UnitTests.Handlers;




[HttpController("handler-test")]
file sealed class SampleTestController : BaseController
{
    [Get("hello")]
    public IHttpResult Hello() => Json(new { message = "hi" });

    [Get("async")]
    public Task<IHttpResult> Async() => Task.FromResult(Json(new { message = "async" }));

    [Get("add")]
    public IHttpResult Add(int a, int b) => Json(new { sum = a + b });

    [Post("submit")]
    public IHttpResult Submit(string name) => Html($"<p>Привет, {name}</p>");
}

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
public sealed class ControllerHandlerTests
{
    private static ControllerHandler CreateHandler(string prefix = "/")
        => new(prefix, Assembly.GetExecutingAssembly());

    [TestMethod]
    public async Task HandleRequest_KnownGetRoute_InvokesControllerAndReturnsJson()
    {
        
        var handler = CreateHandler();

        
        var (response, body) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/handler-test/hello"));

        
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        StringAssert.Contains(body, "\"message\":\"hi\"");
    }

    [TestMethod]
    public async Task HandleRequest_AsyncAction_ReturnsJson()
    {
        var handler = CreateHandler();
        var (response, body) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/handler-test/async"));
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        StringAssert.Contains(body, "\"message\":\"async\"");
    }

    [TestMethod]
    public async Task HandleRequest_QueryParameters_AreBoundAndConverted()
    {
        
        var handler = CreateHandler();

        
        var (_, body) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/handler-test/add?a=2&b=3"));

        
        StringAssert.Contains(body, "\"sum\":5");
    }

    [TestMethod]
    public async Task HandleRequest_InvalidQueryValue_Returns400BadRequest()
    {
        
        var handler = CreateHandler();

        
        var (response, _) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/handler-test/add?a=not-a-number&b=3"));

        
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [TestMethod]
    public async Task HandleRequest_PostFormBody_IsBoundToParameter()
    {
        
        var handler = CreateHandler();
        var content = new FormUrlEncodedContent(new Dictionary<string, string> { ["name"] = "Alex" });

        
        var (response, body) = await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.PostAsync("/handler-test/submit", content));

        
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        StringAssert.Contains(body, "Привет, Alex");
    }

    [TestMethod]
    public async Task HandleRequest_UnknownRoute_PassesRequestToSuccessor()
    {
        
        var successor = new SuccessorStub("/");
        var handler = CreateHandler();
        handler.Successor = successor;

        
        await LoopbackHttp.SendAsync(
            context => handler.HandleRequest(context),
            client => client.GetAsync("/handler-test/unknown"));

        
        Assert.IsTrue(successor.WasCalled);
    }
}
