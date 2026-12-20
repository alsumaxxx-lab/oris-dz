using System.Text;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[HttpController("auth")]
public class AuthController : BaseController
{
    [Get("login")]
    public IHttpResult LoginPage()
    {
        string? filePath = StaticFileHandler.FindFile("login.html");

        if (filePath == null)
            return Html("<h1>404 Not Found</h1>", 404);

        string html = File.ReadAllText(filePath, Encoding.UTF8);
        return Html(html);
    }

    [Post("login")]
    public IHttpResult Login(string login, string password)
    {
        Console.WriteLine("=== Попытка входа ===");
        Console.WriteLine($"Login:    {login}");
        Console.WriteLine($"Password: {password}");
        Console.WriteLine("=====================");

        return Json(new { success = true, message = "Данные формы получены" });
    }

    [Post("steam")]
    public IHttpResult Steam(string login, string password)
    {
        Console.WriteLine("=== Попытка входа (Steam) ===");
        Console.WriteLine($"Login:    {login}");
        Console.WriteLine($"Password: {password}");
        Console.WriteLine("=============================");

        return Json(new { success = true, message = "Данные формы получены" });
    }

    // GET /connection/auth/requestinfo
    // Задание 5: демонстрация доступа контроллера к контексту текущего запроса.
    [Get("requestinfo")]
    public IHttpResult RequestInfo()
    {
        return Json(new
        {
            method = Context.Request.HttpMethod,
            path = Context.Request.Url!.AbsolutePath,
            userAgent = Context.Request.UserAgent ?? string.Empty
        });
    }
}
