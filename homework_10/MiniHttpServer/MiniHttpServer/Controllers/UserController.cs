using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Models;
using MiniHttpServer.ORM;

namespace MiniHttpServer.Controllers;

[HttpController("user")]
public class UserController : BaseController
{
    [Get("profile")]
    [Authorize]
    public IHttpResult Profile()
    {
        var profile = new
        {
            Name = "Alex",
            Age = 20,
            Email = "alex@example.com",
            IsActive = true,
            Address = new { City = "Иваново", Street = "ул. Советская, 1" },
            Hobbies = new[] { "Чтение", "Программирование", "Шахматы" }
        };
        return Page("User/Profile.html", profile);
    }

    [Get("list")]
    public async Task<IHttpResult> List()
    {
        AppSettings settings = ConfigurationManager.Load("settings.json");
        if (string.IsNullOrWhiteSpace(settings.ConnectionString))
            return Html("<h1>Не задана строка подключения к базе данных.</h1>", 500);
        IOrmContext orm = new OrmContext(settings.ConnectionString);
        IReadOnlyList<User> users = await orm.GetAllAsync<User>("Users");
        return Page("User/List.html", new { Users = users });
    }
}
