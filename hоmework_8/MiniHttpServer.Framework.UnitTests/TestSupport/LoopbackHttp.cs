using System.Net;
using System.Net.Sockets;

namespace MiniHttpServer.Framework.UnitTests.TestSupport;





internal static class LoopbackHttp
{
    public static async Task<(HttpResponseMessage Response, string Body)> SendAsync(
        Func<HttpListenerContext, Task> handle,
        Func<HttpClient, Task<HttpResponseMessage>> send)
    {
        int port = GetFreePort();
        var listener = new HttpListener();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/");
        listener.Start();

        Task serverTask = Task.Run(async () =>
        {
            HttpListenerContext context = await listener.GetContextAsync();

            try
            {
                await handle(context);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Обработчик запроса упал: {ex.Message}");
            }
        });

        using var client = new HttpClient
        {
            BaseAddress = new Uri($"http://127.0.0.1:{port}/"),
            Timeout = TimeSpan.FromSeconds(5),
        };

        try
        {
            HttpResponseMessage response = await send(client);
            string body = await response.Content.ReadAsStringAsync();
            return (response, body);
        }
        finally
        {
            await Task.WhenAny(serverTask, Task.Delay(2000));
            listener.Stop();
            listener.Close();
        }
    }

    private static int GetFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
}
