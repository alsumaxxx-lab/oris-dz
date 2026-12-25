using System.Collections.Specialized;
using System.Net;
using System.Reflection;
using System.Web;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.Handlers;

public class ControllerHandler : Handler
{
    private readonly List<RouteDescriptor> routes;
    private readonly IUserSessionService? sessionService;

    public ControllerHandler(string requestPrefix)
        : this(requestPrefix, Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly(), null)
    {
    }

    public ControllerHandler(string requestPrefix, Assembly controllersAssembly)
        : this(requestPrefix, controllersAssembly, null)
    {
    }

    public ControllerHandler(string requestPrefix, IUserSessionService sessionService)
        : this(requestPrefix, Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly(), sessionService)
    {
    }

    public ControllerHandler(string requestPrefix, Assembly controllersAssembly, IUserSessionService? sessionService)
        : base(requestPrefix)
    {
        routes = ControllerRouteTable.BuildRoutes(controllersAssembly);
        this.sessionService = sessionService;
    }

    public override async Task HandleRequest(HttpListenerContext context)
    {
        string path = GetRelativePath(context);
        string httpMethod = context.Request.HttpMethod;
        RouteDescriptor? route = ControllerRouteTable.FindRoute(routes, httpMethod, path);

        if (route == null)
        {
            await PassToSuccessorAsync(context);
            return;
        }

        if (!IsAuthorized(context, route.ControllerType, route.Method))
        {
            await SendTextAsync(context.Response, 401, "401 Unauthorized");
            return;
        }

        object controller = Activator.CreateInstance(
            route.ControllerType,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            binder: null,
            args: null,
            culture: null)!;

        AttachContext(controller, context, sessionService);

        try
        {
            object?[] arguments = BindArguments(context, route.Method);
            object? actionResult = route.Method.Invoke(controller, arguments);
            await RespondAsync(context, route, actionResult);
        }
        catch (ArgumentBindingException ex)
        {
            Console.WriteLine($"Некорректные параметры запроса к {route.ControllerType.Name}.{route.Method.Name}: {ex.Message}");
            await SendTextAsync(context.Response, 400, "400 Bad Request");
            return;
        }
        catch (Exception ex)
        {
            string reason = ex.InnerException?.Message ?? ex.Message;
            Console.WriteLine($"Сбой в {route.ControllerType.Name}.{route.Method.Name}: {reason}");

            try
            {
                await SendTextAsync(context.Response, 500, "500 Internal Server Error");
            }
            catch
            {
            }

            return;
        }

        Console.WriteLine($"{context.Response.StatusCode} {httpMethod} {context.Request.Url!.AbsolutePath}");
    }

    private bool IsAuthorized(HttpListenerContext context, Type controllerType, MethodInfo method)
    {
        bool requiresAuthorization =
            controllerType.IsDefined(typeof(AuthorizeAttribute), true) ||
            method.IsDefined(typeof(AuthorizeAttribute), true);

        if (!requiresAuthorization)
            return true;

        if (sessionService == null)
            return false;

        string? sessionId = context.Request.Cookies["sessionId"]?.Value;
        return sessionService.GetUserId(sessionId).HasValue;
    }

    private static object?[] BindArguments(HttpListenerContext context, MethodInfo method)
    {
        var query = HttpUtility.ParseQueryString(context.Request.Url!.Query);
        var form = new NameValueCollection();

        if (context.Request.HttpMethod == "POST" && context.Request.HasEntityBody)
        {
            using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
            form = HttpUtility.ParseQueryString(reader.ReadToEnd());
        }

        return ArgumentBinder.Bind(method.GetParameters(), query, form);
    }

    private static void AttachContext(object controller, HttpListenerContext context, IUserSessionService? sessionService)
    {
        if (controller is BaseController baseController)
        {
            baseController.InitializeContext(context, sessionService);
            return;
        }

        controller.GetType().GetProperty("Context")?.SetValue(controller, context);
    }

    private static async Task RespondAsync(HttpListenerContext context, RouteDescriptor route, object? actionResult)
    {
        if (actionResult is Task actionTask)
        {
            await actionTask;
            PropertyInfo? resultProperty = actionTask.GetType().GetProperty("Result");
            actionResult = resultProperty?.GetValue(actionTask);
        }

        switch (actionResult)
        {
            case IHttpResult result:
                await result.ExecuteAsync(context.Response);
                context.Response.Close();
                break;
            case null when route.Method.ReturnType == typeof(void):
                context.Response.Close();
                break;
            default:
                Console.WriteLine($"{route.ControllerType.Name}.{route.Method.Name} должен возвращать IHttpResult или void.");
                await SendTextAsync(context.Response, 500, "500 Internal Server Error");
                break;
        }
    }
}
