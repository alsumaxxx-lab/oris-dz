using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[HttpController("user")]
public class UserController : BaseController
{
    
    
    [Get("profile")]
    public IHttpResult Profile()
    {
        var profile = new
        {
            Name = "Alex",
            Age = 20,
            Email = "alex@example.com",
            IsActive = true,
            Address = new
            {
                City = "Иваново",
                Street = "ул. Советская, 1"
            },
            Hobbies = new[] { "Чтение", "Программирование", "Шахматы" }
        };

        return Page("User/Profile.html", profile);
    }

    
    [Get("list")]
    public IHttpResult List()
    {
        var model = new
        {
            Users = new[]
            {
                new { Name = "Alex", IsActive = true },
                new { Name = "Marina", IsActive = false },
                new { Name = "Ivan", IsActive = true },
            }
        };

        return Page("User/List.html", model);
    }
}
