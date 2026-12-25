using System.Net;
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
        const string testLogin = "student";
        const string testPassword = "test123";

        if (login != testLogin || password != testPassword)
        {
            return new JsonResult(new
            {
                Success = false,
                Message = "Неверный логин или пароль"
            }, 401);
        }

        string sessionId = SessionService.CreateSession(1);
        var cookie = new Cookie("sessionId", sessionId, "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddMinutes(30)
        };

        Context.Response.SetCookie(cookie);

        return Json(new
        {
            Success = true,
            Message = "Вход выполнен"
        });
    }

    [Post("logout")]
    public IHttpResult Logout()
    {
        string? sessionId = Context.Request.Cookies["sessionId"]?.Value;
        SessionService.RemoveSession(sessionId);

        var cookie = new Cookie("sessionId", string.Empty, "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddDays(-1)
        };

        Context.Response.SetCookie(cookie);

        return Json(new
        {
            Success = true,
            Message = "Выход выполнен"
        });
    }

    [Post("steam")]
    public IHttpResult Steam(string login, string password)
    {
        Console.WriteLine($"Steam login received: {login}");
        return Json(new { success = true, message = "Данные формы получены" });
    }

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
