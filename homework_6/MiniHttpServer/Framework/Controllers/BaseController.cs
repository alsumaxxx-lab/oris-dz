using System.Net;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController
{
    // Проставляется ControllerHandler-ом для конкретного HTTP-запроса,
    // поэтому не может быть статическим полем — иначе он был бы общим
    // для всех одновременно обрабатываемых запросов.
    protected HttpListenerContext Context { get; private set; } = null!;

    // Вызывается только инфраструктурой фреймворка (ControllerHandler)
    // сразу после создания экземпляра контроллера под конкретный запрос.
    internal void InitializeContext(HttpListenerContext context)
    {
        Context = context;
    }

    protected IHttpResult Html(string html, int statusCode = 200)
        => new HtmlResult(html, statusCode);

    protected IHttpResult Json(object? data, int statusCode = 200)
        => new JsonResult(data, statusCode);
}
