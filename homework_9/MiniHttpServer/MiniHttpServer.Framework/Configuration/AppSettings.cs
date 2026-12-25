namespace MiniHttpServer.Framework.Configuration;

public class AppSettings
{
    public ServerSettings Server { get; set; } = new();
    public string ConnectionString { get; set; } = string.Empty;
}

public class ServerSettings
{
    public string Port { get; set; } = "9999";
    public string Host { get; set; } = "127.0.0.1";
    public string Path { get; set; } = "";
}
