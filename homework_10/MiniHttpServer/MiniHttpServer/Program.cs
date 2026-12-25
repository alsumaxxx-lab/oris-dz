using System.Text;
using MiniHttpServer.Framework;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Services.Authentication;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

AppSettings settings = ConfigurationManager.Load("settings.json");
var sessionService = new UserSessionService();
var server = new HttpServer(settings, sessionService);

server.Start();

while (true)
{
    string? command = Console.ReadLine();

    if (command == "stop")
    {
        server.Stop();
        break;
    }
}
