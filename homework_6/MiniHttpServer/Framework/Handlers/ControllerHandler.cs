using System.Net;
using System.Reflection;
using System.Web;

using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Handlers
{
    public class ControllerHandler : Handler
    {
        private record Route(string Key, string HttpMethod, Type ControllerType, MethodInfo Method);

        private readonly List<Route> routes = new();

        public ControllerHandler(string requestPrefix) : base(requestPrefix)
        {
            foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
            {
                var controllerAttr = type.GetCustomAttribute<HttpControllerAttribute>();
                if (controllerAttr == null) continue;

                foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
                {
                    var get = method.GetCustomAttribute<GetAttribute>();
                    if (get != null)
                        routes.Add(new Route($"{controllerAttr.Name}/{get.Route}", "GET", type, method));

                    var post = method.GetCustomAttribute<PostAttribute>();
                    if (post != null)
                        routes.Add(new Route($"{controllerAttr.Name}/{post.Route}", "POST", type, method));
                }
            }
        }

        public override async Task HandleRequest(HttpListenerContext context)
        {
            string path = GetRelativePath(context).Trim('/');
            string httpMethod = context.Request.HttpMethod;

            Route? route = routes.FirstOrDefault(r =>
                r.HttpMethod == httpMethod &&
                r.Key.Equals(path, StringComparison.OrdinalIgnoreCase));

            if (route == null)
            {
                await PassToSuccessorAsync(context);
                return;
            }

            object?[] arguments = BindArguments(context, route.Method);

            object controller = Activator.CreateInstance(route.ControllerType)!;
            AttachContext(controller, context);

            try
            {
                object? actionResult = route.Method.Invoke(controller, arguments);
                await RespondAsync(context, route, actionResult);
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
                    // Контроллер мог уже частично записать и закрыть ответ сам — игнорируем.
                }

                return;
            }

            Console.WriteLine($"200 {httpMethod} {context.Request.Url!.AbsolutePath}");
        }

        private static object?[] BindArguments(HttpListenerContext context, MethodInfo method)
        {
            var query = HttpUtility.ParseQueryString(context.Request.Url!.Query);
            var form = new System.Collections.Specialized.NameValueCollection();

            if (context.Request.HttpMethod == "POST" && context.Request.HasEntityBody)
            {
                using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                form = HttpUtility.ParseQueryString(reader.ReadToEnd());
            }

            ParameterInfo[] parameters = method.GetParameters();
            object?[] arguments = new object?[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
            {
                string? raw = form[parameters[i].Name] ?? query[parameters[i].Name];
                arguments[i] = raw == null ? null : Convert.ChangeType(raw, parameters[i].ParameterType);
            }

            return arguments;
        }

        private static void AttachContext(object controller, HttpListenerContext context)
        {
            if (controller is BaseController baseController)
            {
                baseController.InitializeContext(context);
                return;
            }

            // Контроллеры, пока не унаследованные от BaseController, по-прежнему
            // получают контекст через публичное свойство Context (reflection).
            controller.GetType().GetProperty("Context")?.SetValue(controller, context);
        }

        private static async Task RespondAsync(HttpListenerContext context, Route route, object? actionResult)
        {
            switch (actionResult)
            {
                case IHttpResult result:
                    await result.ExecuteAsync(context.Response);
                    context.Response.Close();
                    break;

                case null when route.Method.ReturnType == typeof(void):
                    // Контроллер старого образца сам записал и закрыл ответ.
                    context.Response.Close();
                    break;

                default:
                    Console.WriteLine(
                        $"{route.ControllerType.Name}.{route.Method.Name} должен возвращать IHttpResult или void.");
                    await SendTextAsync(context.Response, 500, "500 Internal Server Error");
                    break;
            }
        }
    }
}
