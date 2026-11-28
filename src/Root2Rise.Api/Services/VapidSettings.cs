using System.Text.Json;
using WebPush;

namespace Root2Rise.Api.Services;

public sealed record VapidSettings(string PublicKey, string PrivateKey, string Subject)
{
    public static VapidSettings LoadOrCreate(string dataDirectory)
    {
        var subject = Environment.GetEnvironmentVariable("ROOT2RISE_VAPID_SUBJECT") ?? "mailto:root2rise-local@localhost";
        var envPublic = Environment.GetEnvironmentVariable("ROOT2RISE_VAPID_PUBLIC_KEY");
        var envPrivate = Environment.GetEnvironmentVariable("ROOT2RISE_VAPID_PRIVATE_KEY");
        if (!string.IsNullOrWhiteSpace(envPublic) && !string.IsNullOrWhiteSpace(envPrivate))
            return new VapidSettings(envPublic, envPrivate, subject);

        var settingsPath = Path.Combine(dataDirectory, "settings.local.json");
        if (File.Exists(settingsPath))
        {
            var stored = JsonSerializer.Deserialize<VapidSettings>(File.ReadAllText(settingsPath));
            if (stored is not null && !string.IsNullOrWhiteSpace(stored.PublicKey) && !string.IsNullOrWhiteSpace(stored.PrivateKey))
                return stored with { Subject = subject };
        }

        var keys = VapidHelper.GenerateVapidKeys();
        var generated = new VapidSettings(keys.PublicKey, keys.PrivateKey, subject);
        File.WriteAllText(settingsPath, JsonSerializer.Serialize(generated, new JsonSerializerOptions { WriteIndented = true }));
        return generated;
    }
}
