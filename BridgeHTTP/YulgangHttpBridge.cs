using System.Security.Cryptography; // added for DES


using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace YulgangHttpBridge
{
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Server { get; set; }
    }

    class Program
    {
        static async Task<int> Main(string[] args)
        {
            const string prefix = "http://localhost:8080/";
            using var listener = new HttpListener();
            listener.Prefixes.Add(prefix);
            listener.Start();
            Console.WriteLine("[BridgeHTTP] Listening on " + prefix);
            var cts = new CancellationTokenSource();
            while (!cts.IsCancellationRequested)
            {
                HttpListenerContext ctx;
                try
                {
                    ctx = await listener.GetContextAsync();
                }
                catch { break; }
                _ = Task.Run(async () =>
                {
                    try {
                        if (!ctx.Request.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase))
                        {
                            ctx.Response.StatusCode = 405; ctx.Response.Close(); return;}
                        string body; using (var reader = new System.IO.StreamReader(ctx.Request.InputStream, ctx.Request.ContentEncoding)) { body = await reader.ReadToEndAsync(); }
                        LoginRequest req = null;
                        if (!string.IsNullOrWhiteSpace(body))
                        {
                            try { req = System.Text.Json.JsonSerializer.Deserialize<LoginRequest>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); }
                            catch { req = null; }
                        }
                        if (req == null || string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                        { ctx.Response.StatusCode = 400; await ctx.Response.WriteAsync("Missing username or password"); return; }
                        Console.WriteLine("[BridgeHTTP] Got login for user=" + req.Username);
                        var resp = await ForwardToLoginServer(req.Username, req.Password, cts.Token);
                        if (resp != null) { ctx.Response.StatusCode = 200; ctx.Response.ContentType = "application/json"; await ctx.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new { status = "ok", token = resp })); }
                        else { ctx.Response.StatusCode = 500; ctx.Response.ContentType = "application/json"; await ctx.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new { status = "error", message = "login server not available" })); }
                    } catch (Exception ex) { ctx?.Response.StatusCode = 500; await ctx?.Response.WriteAsync($"{{\"error\":\"{ex.Message}\"}}"); }
                });
            }
            return 0;
        }
        private static async Task<string> ForwardToLoginServer(string user, string pass, CancellationToken ct)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    var task = client.ConnectAsync("127.0.0.1", 1303);
                    var finished = await Task.WhenAny(task, Task.Delay(3000, ct));
                    if (finished != task) return null;
                    using (var ns = client.GetStream())
                    {
                        var plaintext = Encoding.UTF8.GetBytes($"LOGIN|{user}|{pass}");
                        var encrypted = EncryptDes(plaintext, "12345678", "12345678");
                        var frame = new byte[8 + encrypted.Length + 2];
                        frame[0] = 0xCC; frame[1] = 0x99;
                        BitConverter.GetBytes(encrypted.Length).CopyTo(frame, 2);
                        Buffer.BlockCopy(encrypted, 0, frame, 6, encrypted.Length);
                        frame[frame.Length - 2] = 0x55; frame[frame.Length - 1] = 0xAA;
                        await ns.WriteAsync(frame, 0, frame.Length, ct);
                        var buf = new byte[4096]; int n = await ns.ReadAsync(buf, 0, buf.Length, ct);
                        if (n > 0) return Convert.ToBase64String(buf, 0, n);
                        return null;
                    }
                }
            } catch { return null; }
        }
    }
}
