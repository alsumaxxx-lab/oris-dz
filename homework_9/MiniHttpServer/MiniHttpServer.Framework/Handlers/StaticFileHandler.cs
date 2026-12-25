using System.Net;
using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.Handlers
{
    public class StaticFileHandler : Handler
    {
        
        
        public static string StaticRoot => Path.GetFullPath("static");

        public StaticFileHandler(string requestPrefix) : base(requestPrefix)
        {
        }

        public override async Task HandleRequest(HttpListenerContext context)
        {
            string? filePath = FindFile(GetRelativePath(context));

            if (filePath == null)
            {
                await PassToSuccessorAsync(context);
                return;
            }

            await SendFileAsync(context.Response, filePath);
            Console.WriteLine($"200 {context.Request.Url!.AbsolutePath}");
        }

        public static string? FindFile(string relativePath)
        {
            relativePath = relativePath.Replace('\\', '/').Trim('/');
            if (relativePath == "")
                relativePath = "index.html";

            var candidates = new List<string> { relativePath };
            if (!Path.HasExtension(relativePath))
                candidates.Add(relativePath + ".html");

            foreach (string candidate in candidates)
            {
                string full = Path.GetFullPath(Path.Combine(StaticRoot, candidate));

                if (!full.StartsWith(StaticRoot + Path.DirectorySeparatorChar))
                    return null;

                if (File.Exists(full))
                    return full;
            }

            if (!Directory.Exists(StaticRoot))
                return null;

            foreach (string candidate in candidates)
            {
                string? found = Directory
                    .EnumerateFiles(StaticRoot, "*", SearchOption.AllDirectories)
                    .FirstOrDefault(f =>
                    {
                        string rel = Path.GetRelativePath(StaticRoot, f).Replace('\\', '/');
                        return rel.Equals(candidate, StringComparison.OrdinalIgnoreCase)
                               || rel.EndsWith("/" + candidate, StringComparison.OrdinalIgnoreCase);
                    });

                if (found != null)
                    return found;
            }

            return null;
        }

        private static async Task SendFileAsync(HttpListenerResponse response, string filePath)
        {
            string extension = Path.GetExtension(filePath);
            string contentType = MimeTypeProvider.GetContentType(extension);

            byte[] buffer = await File.ReadAllBytesAsync(filePath);

            response.StatusCode = 200;
            response.ContentType = contentType;
            response.ContentLength64 = buffer.Length;
            await response.OutputStream.WriteAsync(buffer);
            response.Close();
        }
    }
}
