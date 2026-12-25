namespace MiniHttpServer.Framework.Content;

public static class MimeTypeProvider
{
    private const string DefaultContentType = "application/octet-stream";

    private static readonly Dictionary<string, string> MimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".html"] = "text/html; charset=utf-8",
        [".css"] = "text/css; charset=utf-8",
        [".js"] = "text/javascript; charset=utf-8",
        [".json"] = "application/json",
        [".txt"] = "text/plain; charset=utf-8",
        [".png"] = "image/png",
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".gif"] = "image/gif",
        [".svg"] = "image/svg+xml",
        [".ico"] = "image/vnd.microsoft.icon",
        [".mp3"] = "audio/mpeg",
        [".mp4"] = "video/mp4",
        [".woff2"] = "font/woff2",
        [".pdf"] = "application/pdf",
        [".zip"] = "application/zip",
    };

    
    public static string GetContentType(string extension)
    {
        if (string.IsNullOrEmpty(extension))
            return DefaultContentType;

        if (extension[0] != '.')
            extension = "." + extension;

        return MimeTypes.GetValueOrDefault(extension, DefaultContentType);
    }
}
