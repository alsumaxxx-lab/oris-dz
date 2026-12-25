using System.Text;
using MiniHttpServer.Framework;
using MiniHttpServer.Framework.Configuration;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

AppSettings settings = ConfigurationManager.Load("settings.json");

HttpServer server = new HttpServer(settings);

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
