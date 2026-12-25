using System.Reflection;
using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.Routing;



public static class ControllerRouteTable
{
    public static List<RouteDescriptor> BuildRoutes(Assembly assembly)
    {
        var routes = new List<RouteDescriptor>();

        foreach (Type type in assembly.GetTypes())
        {
            var controllerAttribute = type.GetCustomAttribute<HttpControllerAttribute>();
            if (controllerAttribute == null)
                continue;

            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                var get = method.GetCustomAttribute<GetAttribute>();
                if (get != null)
                    routes.Add(new RouteDescriptor($"{controllerAttribute.Name}/{get.Route}", "GET", type, method));

                var post = method.GetCustomAttribute<PostAttribute>();
                if (post != null)
                    routes.Add(new RouteDescriptor($"{controllerAttribute.Name}/{post.Route}", "POST", type, method));
            }
        }

        return routes;
    }

    public static RouteDescriptor? FindRoute(IEnumerable<RouteDescriptor> routes, string httpMethod, string path)
    {
        path = path.Trim('/');

        return routes.FirstOrDefault(route =>
            route.HttpMethod.Equals(httpMethod, StringComparison.OrdinalIgnoreCase) &&
            route.Key.Equals(path, StringComparison.OrdinalIgnoreCase));
    }
}
