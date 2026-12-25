namespace MiniHttpServer.Framework.Routing;

public sealed class ArgumentBindingException : Exception
{
    public ArgumentBindingException(string message) : base(message)
    {
    }
}
