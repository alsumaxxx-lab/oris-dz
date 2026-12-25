using System.Reflection;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;



[HttpController("sample")]
file sealed class SampleController
{
    [Get("hello")]
    public string Hello() => "hi";

    [Post("echo")]
    public string Echo(string text) => text;
}

file sealed class ControllerWithoutAttribute
{
    [Get("ignored")]
    public string Ignored() => "ignored";
}

[TestClass]
public sealed class ControllerRouteTableTests
{
    [TestMethod]
    public void BuildRoutes_MethodMarkedWithGet_IsFoundByGetRequest()
    {
        
        List<RouteDescriptor> routes = ControllerRouteTable.BuildRoutes(Assembly.GetExecutingAssembly());

        
        RouteDescriptor? route = ControllerRouteTable.FindRoute(routes, "GET", "sample/hello");

        
        Assert.IsNotNull(route);
        Assert.AreEqual(typeof(SampleController), route!.ControllerType);
    }

    [TestMethod]
    public void BuildRoutes_MethodMarkedWithPost_IsFoundByPostRequest()
    {
        
        List<RouteDescriptor> routes = ControllerRouteTable.BuildRoutes(Assembly.GetExecutingAssembly());

        
        RouteDescriptor? route = ControllerRouteTable.FindRoute(routes, "POST", "sample/echo");

        
        Assert.IsNotNull(route);
    }

    [TestMethod]
    public void BuildRoutes_ClassWithoutControllerAttribute_IsIgnored()
    {
        
        List<RouteDescriptor> routes = ControllerRouteTable.BuildRoutes(Assembly.GetExecutingAssembly());

        
        bool wasDiscovered = routes.Any(route => route.ControllerType == typeof(ControllerWithoutAttribute));

        
        Assert.IsFalse(wasDiscovered);
    }

    [TestMethod]
    public void FindRoute_SameRouteWrongHttpMethod_ReturnsNull()
    {
        
        List<RouteDescriptor> routes = ControllerRouteTable.BuildRoutes(Assembly.GetExecutingAssembly());

        
        RouteDescriptor? route = ControllerRouteTable.FindRoute(routes, "POST", "sample/hello");

        
        Assert.IsNull(route);
    }

    [TestMethod]
    public void FindRoute_PathWithSurroundingSlashes_StillMatches()
    {
        
        List<RouteDescriptor> routes = ControllerRouteTable.BuildRoutes(Assembly.GetExecutingAssembly());

        
        RouteDescriptor? route = ControllerRouteTable.FindRoute(routes, "GET", "/sample/hello/");

        
        Assert.IsNotNull(route);
    }

    [TestMethod]
    public void FindRoute_UnknownPath_ReturnsNull()
    {
        
        List<RouteDescriptor> routes = ControllerRouteTable.BuildRoutes(Assembly.GetExecutingAssembly());

        
        RouteDescriptor? route = ControllerRouteTable.FindRoute(routes, "GET", "sample/unknown");

        
        Assert.IsNull(route);
    }
}
