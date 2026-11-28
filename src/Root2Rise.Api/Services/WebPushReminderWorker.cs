using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Root2Rise.Api.Data;
using WebPush;

namespace Root2Rise.Api.Services;

public sealed class WebPushReminderWorker(IServiceScopeFactory scopeFactory, ILogger<WebPushReminderWorker> logger, VapidSettings vapid) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await DispatchDueAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task DispatchDueAsync(CancellationToken token)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var due = await db.Notifications.Where(n => n.ReadAt == null && n.DeliveredAt == null && n.DueAt <= DateTime.UtcNow).OrderBy(n => n.DueAt).Take(50).ToListAsync(token);
        foreach (var item in due)
        {
            var subscriptions = await db.PushSubscriptions.Where(s => s.UserId == item.UserId).ToListAsync(token);
            var delivered = false;
            foreach (var stored in subscriptions)
            {
                try
                {
                    var client = new WebPushClient();
                    var subscription = new WebPush.PushSubscription(stored.Endpoint, stored.P256dh, stored.Auth);
                    var payload = JsonSerializer.Serialize(new { title = item.Title, body = item.Message, url = "/#/notifications", tag = $"root2rise-{item.Id}" });
                    await client.SendNotificationAsync(subscription, payload, new VapidDetails(vapid.Subject, vapid.PublicKey, vapid.PrivateKey), token);
                    delivered = true;
                }
                catch (WebPushException ex) when (ex.StatusCode is System.Net.HttpStatusCode.Gone or System.Net.HttpStatusCode.NotFound)
                {
                    db.PushSubscriptions.Remove(stored);
                    logger.LogInformation("Removed expired Web Push subscription {SubscriptionId}", stored.Id);
                }
                catch (Exception ex) when (ex is WebPushException or HttpRequestException or TaskCanceledException)
                {
                    logger.LogWarning(ex, "Web Push delivery failed for reminder {ReminderId}; it remains in the in-app center", item.Id);
                }
            }
            if (delivered) item.DeliveredAt = DateTime.UtcNow;
        }
        await db.SaveChangesAsync(token);
    }
}
