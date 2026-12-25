using System.Text.Json;

namespace MiniHttpServer.Framework.Configuration;

public static class ConfigurationManager
{
    public static AppSettings Load(string path = "settings.json")
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
    }
}
