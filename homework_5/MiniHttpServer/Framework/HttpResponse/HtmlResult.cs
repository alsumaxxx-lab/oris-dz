using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MiniHttpServer.Framework.HttpResponse;

public class HtmlResult
{
    private readonly string _html;

    public HtmlResult(string html)
    {
        _html = html;
    }
    
}