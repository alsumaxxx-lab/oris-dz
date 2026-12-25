using System.Net;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.Results;

public sealed class PageResult : IHttpResult
{
    public static string TemplatesRoot => Path.GetFullPath("Templates");

    
    
    
    private static readonly IHtmlTemplateRenderer DefaultRenderer = new HtmlTemplateRenderer();

    private readonly string _templatePath;
    private readonly object _dataModel;
    private readonly int _statusCode;
    private readonly IHtmlTemplateRenderer _renderer;

    public PageResult(string templatePath, object dataModel, int statusCode = 200, IHtmlTemplateRenderer? renderer = null)
    {
        _templatePath = templatePath;
        _dataModel = dataModel;
        _statusCode = statusCode;
        _renderer = renderer ?? DefaultRenderer;
    }

    public Task ExecuteAsync(HttpListenerResponse response, CancellationToken cancellationToken = default)
    {
        string fullPath = Path.Combine(TemplatesRoot, _templatePath);
        string html = _renderer.RenderFromFile(fullPath, _dataModel);

        
        var htmlResult = new HtmlResult(html, _statusCode);
        return htmlResult.ExecuteAsync(response, cancellationToken);
    }
}
