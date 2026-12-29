using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FinanceBot.Api.Endpoints;

public record WahaWebhook(string Event, string Session, WahaMe? Me, JsonElement Payload);
public record WahaMe(string Id);
public record WahaMessage(string Id, string From, string? To, bool FromMe, string? Body, string? Source);

public static class WahaWebhookEndpoint
{
    public static void MapWahaWebhook(this WebApplication app) =>
        app.MapPost("/webhooks/waha", async (HttpRequest req, IConfiguration config, ILogger<Program> log) =>
        {
            using var ms = new MemoryStream();
            await req.Body.CopyToAsync(ms);
            var body = ms.ToArray();

            log.LogInformation("Webhook recebido: {Size} bytes, assinado: {Signed}",
            body.Length, req.Headers.ContainsKey("X-Webhook-Hmac"));

            var key = Encoding.UTF8.GetBytes(config["Waha:HmacKey"]!);
            var expected = Convert.ToHexStringLower(HMACSHA512.HashData(key, body));
            var received = req.Headers["X-Webhook-Hmac"].ToString().ToLowerInvariant();

            if (!CryptographicOperations.FixedTimeEquals(
                    Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(received)))
                return Results.Unauthorized();

            var hook = JsonSerializer.Deserialize<WahaWebhook>(body, JsonSerializerOptions.Web)!;
            if (hook.Event != "message.any" || hook.Me is null)
                return Results.Ok();

            var msg = hook.Payload.Deserialize<WahaMessage>(JsonSerializerOptions.Web)!;
            var me = hook.Me.Id;

            if (msg.FromMe && msg.Source != "api")
                log.LogInformation("from={From} to={To} me={Me}", msg.From, msg.To, me);

            if (msg.FromMe && msg.Source != "api" && msg.From == me && (msg.To is null || msg.To == me))
                log.LogInformation("Comando em {Session}: {Body}", hook.Session, msg.Body);

            return Results.Ok();
        });
}