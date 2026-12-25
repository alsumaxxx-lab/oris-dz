namespace MiniHttpServer.HtmlTemplating;





public sealed class TemplateParseException : Exception
{
    public TemplateParseException(string message) : base(message)
    {
    }
}
