using System.Reflection;

namespace MiniHttpServer.Framework.Routing;

public sealed record RouteDescriptor(string Key, string HttpMethod, Type ControllerType, MethodInfo Method);
