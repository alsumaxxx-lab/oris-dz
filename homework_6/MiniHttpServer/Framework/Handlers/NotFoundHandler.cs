using System.Net;

namespace MiniHttpServer.Framework.Handlers
{
    // Последнее звено цепочки: сюда запрос попадает, если его не распознали
    // ни StaticFileHandler, ни ControllerHandler.
    public class NotFoundHandler : Handler
    {
        private const string CustomPageFileName = "404.html";

        public NotFoundHandler(string requestPrefix) : base(requestPrefix)
        {
        }

        public override async Task HandleRequest(HttpListenerContext context)
        {
            string? customPagePath = StaticFileHandler.FindFile(CustomPageFileName);

            if (customPagePath == null)
            {
                await SendTextAsync(context.Response, 404, "404 Not Found");
                return;
            }

            byte[] buffer = await File.ReadAllBytesAsync(customPagePath);

            context.Response.StatusCode = 404;
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer);
            context.Response.Close();

            Console.WriteLine($"404 {context.Request.Url?.AbsolutePath}");
        }
    }
}
