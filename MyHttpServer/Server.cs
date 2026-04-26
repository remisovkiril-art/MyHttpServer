using System;
using System.Net;
using System.Text;
using System.IO;
using System.Threading.Tasks;
namespace MyHttpServer;
internal class Server
{
    readonly string _HOST = "http://localhost:5000/";
    public async Task RunServer()
    {
        HttpListener server = new HttpListener();
        server.Prefixes.Add(_HOST);
        server.Start();
        Console.WriteLine($"Server started at {_HOST}");
        while (true)
        {
            try
            {
                var ctx = await server.GetContextAsync();
                var req = ctx.Request;
                var res = ctx.Response;
                string url = req.Url?.AbsolutePath ?? "/";
                Console.WriteLine($"{req.HttpMethod} {url}");
                string path = GetPath(url);
                if (!File.Exists(path))
                {
                    Console.WriteLine($"File not found: {path}");
                    res.StatusCode = 404;
                    path = Path.Combine("wwwroot", "pages", "notfound.html");
                }
                else
                {
                    res.StatusCode = 200;
                }
                byte[] bytes = await File.ReadAllBytesAsync(path);
                res.ContentType = GetContentType(path);
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
                res.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
    private string GetPath(string url)
    {
        if (url == "/")
            return Path.Combine("wwwroot", "pages", "index.html");
        if (url == "/about")
            return Path.Combine("wwwroot", "pages", "about.html");
        if (url == "/contact")
            return Path.Combine("wwwroot", "pages", "contacts.html");
        string relativePath = url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        return Path.Combine("wwwroot", relativePath);
    }
    private string GetContentType(string path)
    {
        string extension = Path.GetExtension(path).ToLower();
        return extension switch
        {
            ".html" => "text/html",
            ".css" => "text/css",
            ".jpg" => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".svg" => "image/svg+xml",
            _ => "application/octet-stream",
        };
    }
}
