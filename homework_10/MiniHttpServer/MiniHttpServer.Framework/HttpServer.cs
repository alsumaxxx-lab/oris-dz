using System.Net;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework;

public class HttpServer
{
    private readonly HttpListener server;
    private readonly string urlPrefix;
    private readonly Handler firstHandler;

    public HttpServer(AppSettings settings) : this(settings, null)
    {
    }

    public HttpServer(AppSettings settings, IUserSessionService? sessionService)
    {
        server = new HttpListener();

        string path = settings.Server.Path.Trim('/');
        string requestPrefix = path == "" ? "/" : $"/{path}/";

        urlPrefix = $"http://{settings.Server.Host}:{settings.Server.Port}{requestPrefix}";
        server.Prefixes.Add(urlPrefix);

        var staticFileHandler = new StaticFileHandler(requestPrefix);
        var controllerHandler = new ControllerHandler(
            requestPrefix,
            System.Reflection.Assembly.GetEntryAssembly() ?? System.Reflection.Assembly.GetExecutingAssembly(),
            sessionService);
        var notFoundHandler = new NotFoundHandler(requestPrefix);

        staticFileHandler.Successor = controllerHandler;
        controllerHandler.Successor = notFoundHandler;
        firstHandler = staticFileHandler;
    }

    public void Start()
    {
        server.Start();
        Console.WriteLine("Сервер запущен и слушает: " + urlPrefix);
        _ = Listen();
    }

    public void Stop()
    {
        server.Stop();
        Console.WriteLine("Сервер завершил работу");
    }

    private async Task Listen()
    {
        while (server.IsListening)
        {
            try
            {
                var context = await server.GetContextAsync();

                try
                {
                    await firstHandler.HandleRequest(context);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка обработки: " + ex.Message);
                    Handler.SendText(context.Response, 500, "500 Internal Server Error");
                }
            }
            catch (HttpListenerException)
            {
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}
