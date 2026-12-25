using System.Net;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController
{
    protected HttpListenerContext Context { get; private set; } = null!;
    protected IUserSessionService SessionService { get; private set; } = null!;

    internal void InitializeContext(HttpListenerContext context, IUserSessionService? sessionService)
    {
        Context = context;
        SessionService = sessionService!;
    }

    protected IHttpResult Html(string html, int statusCode = 200)
        => new HtmlResult(html, statusCode);

    protected IHttpResult Json(object? data, int statusCode = 200)
        => new JsonResult(data, statusCode);

    protected IHttpResult Page(string templatePath, object dataModel, int statusCode = 200)
        => new PageResult(templatePath, dataModel, statusCode);
}
