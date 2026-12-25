using System.Collections.Specialized;
using System.Reflection;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

file sealed class DummyAction
{
    public void Invoke(int id, string name, bool isActive)
    {
    }
}

[TestClass]
public sealed class ArgumentBinderTests
{
    private static ParameterInfo[] GetDummyParameters()
        => typeof(DummyAction).GetMethod(nameof(DummyAction.Invoke))!.GetParameters();

    [TestMethod]
    public void Bind_ValuesInQueryString_ConvertedToDeclaredParameterTypes()
    {
        
        var query = new NameValueCollection { ["id"] = "15", ["name"] = "Alex", ["isActive"] = "true" };
        var form = new NameValueCollection();

        
        object?[] arguments = ArgumentBinder.Bind(GetDummyParameters(), query, form);

        
        Assert.AreEqual(15, arguments[0]);
        Assert.AreEqual("Alex", arguments[1]);
        Assert.AreEqual(true, arguments[2]);
    }

    [TestMethod]
    public void Bind_ValuePresentInBothQueryAndForm_FormValueWins()
    {
        
        var query = new NameValueCollection { ["name"] = "FromQuery" };
        var form = new NameValueCollection { ["name"] = "FromForm" };
        ParameterInfo[] parameters = { GetDummyParameters()[1] }; 

        
        object?[] arguments = ArgumentBinder.Bind(parameters, query, form);

        
        Assert.AreEqual("FromForm", arguments[0]);
    }

    [TestMethod]
    public void Bind_ParameterMissingFromRequest_ResultsInNull()
    {
        
        var query = new NameValueCollection();
        var form = new NameValueCollection();

        
        object?[] arguments = ArgumentBinder.Bind(GetDummyParameters(), query, form);

        
        Assert.IsNull(arguments[0]);
        Assert.IsNull(arguments[1]);
    }

    [TestMethod]
    public void Bind_NonNumericValueForIntParameter_ThrowsArgumentBindingException()
    {
        
        var query = new NameValueCollection { ["id"] = "not-a-number" };
        var form = new NameValueCollection();
        ParameterInfo[] parameters = { GetDummyParameters()[0] }; 

        
        Assert.ThrowsExactly<ArgumentBindingException>(() => ArgumentBinder.Bind(parameters, query, form));
    }

    [TestMethod]
    public void Bind_NoParameters_ReturnsEmptyArray()
    {
        
        ParameterInfo[] parameters = Array.Empty<ParameterInfo>();

        
        object?[] arguments = ArgumentBinder.Bind(parameters, new NameValueCollection(), new NameValueCollection());

        
        Assert.AreEqual(0, arguments.Length);
    }
}
