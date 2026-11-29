using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Root2Rise.Api.Data;
using Root2Rise.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
var dbPath = Environment.GetEnvironmentVariable("ROOT2RISE_DB_PATH");
if (string.IsNullOrWhiteSpace(dbPath))
{
    var localData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Root2Rise");
    Directory.CreateDirectory(localData);
    dbPath = Path.Combine(localData, "root2rise.db");
}
else Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dbPath))!);
var keysPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(dbPath))!, "Root2Rise-keys");
Directory.CreateDirectory(keysPath);
builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(keysPath));

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireNonAlphanumeric = false;
    options.SignIn.RequireConfirmedEmail = true; // confirmation links are surfaced by the local Development inbox
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "Root2Rise.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.LoginPath = "/login";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api")) { context.Response.StatusCode = StatusCodes.Status401Unauthorized; return Task.CompletedTask; }
        context.Response.Redirect(context.RedirectUri); return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api")) { context.Response.StatusCode = StatusCodes.Status403Forbidden; return Task.CompletedTask; }
        context.Response.Redirect(context.RedirectUri); return Task.CompletedTask;
    };
});
builder.Services.AddAuthorization(options => options.AddPolicy("Admin", policy => policy.RequireRole("Admin")));
builder.Services.AddCors(options => options.AddPolicy("local-ui", policy => policy
    .WithOrigins("http://localhost:5173", "https://localhost:5173")
    .AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
builder.Services.AddOpenApi();
builder.Services.AddHttpClient("SoilModel", client =>
{
    client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("ROOT2RISE_SOIL_API_URL") ?? "http://127.0.0.1:8000/");
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddSingleton<DevelopmentMailOutbox>();
var dataDirectory = Path.GetDirectoryName(Path.GetFullPath(dbPath))!;
builder.Services.AddSingleton(VapidSettings.LoadOrCreate(dataDirectory));
builder.Services.AddHostedService<WebPushReminderWorker>();

var app = builder.Build();
var webOrigin = Environment.GetEnvironmentVariable("ROOT2RISE_WEB_ORIGIN") ?? "http://localhost:5173";
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

app.UseCors("local-ui");
if (Directory.Exists(app.Environment.WebRootPath))
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
}
app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", application = "Root2Rise" }));
app.MapPost("/api/auth/register", async (RegisterRequest request, UserManager<AppUser> users, DevelopmentMailOutbox mail) =>
{
    var user = new AppUser { UserName = request.Email.Trim(), Email = request.Email.Trim(), DisplayName = request.Name.Trim(), PreferredLanguage = request.Language is "ar" ? "ar" : "en" };
    var result = await users.CreateAsync(user, request.Password);
    if (!result.Succeeded) return Results.ValidationProblem(result.Errors.GroupBy(x => x.Code).ToDictionary(x => x.Key, x => x.Select(e => e.Description).ToArray()));
    var token = await users.GenerateEmailConfirmationTokenAsync(user);
    var link = $"{webOrigin}/#/confirm-email?user={Uri.EscapeDataString(user.Id)}&token={Uri.EscapeDataString(token)}";
    mail.Add("Confirm your Root2Rise account", link);
    return Results.Ok(new { message = "Account created. In this local demo, open the confirmation link shown in the Development inbox.", developmentConfirmationLink = app.Environment.IsDevelopment() ? link : null });
});
app.MapPost("/api/auth/confirm-email", async (ConfirmRequest request, UserManager<AppUser> users) =>
{
    var user = await users.FindByIdAsync(request.UserId);
    if (user is null) return Results.NotFound();
    var result = await users.ConfirmEmailAsync(user, request.Token);
    return result.Succeeded ? Results.Ok(new { message = "Email confirmed" }) : Results.BadRequest(new { message = "Confirmation link is invalid or expired" });
});
app.MapPost("/api/auth/login", async (LoginRequest request, SignInManager<AppUser> signIn, UserManager<AppUser> users) =>
{
    var user = await users.FindByEmailAsync(request.Email);
    if (user is null) return Results.Unauthorized();
    var result = await signIn.PasswordSignInAsync(user, request.Password, request.RememberMe, true);
    if (!result.Succeeded) return Results.Unauthorized();
    return Results.Ok(new { user.Id, user.Email, user.DisplayName, user.PreferredLanguage, user.HasCompletedOnboarding, isAdmin = await users.IsInRoleAsync(user, "Admin") });
});
app.MapPost("/api/auth/logout", async (SignInManager<AppUser> signIn) => { await signIn.SignOutAsync(); return Results.Ok(); });
app.MapGet("/api/auth/me", async (ClaimsPrincipal principal, UserManager<AppUser> users) =>
{
    var user = await users.GetUserAsync(principal);
    return user is null ? Results.Unauthorized() : Results.Ok(new { user.Id, user.Email, user.DisplayName, user.PreferredLanguage, user.ExperienceLevel, user.Location, user.DailyCareMinutes, user.HasCompletedOnboarding, isAdmin = principal.IsInRole("Admin") });
}).RequireAuthorization();
app.MapPut("/api/profile", async (ProfileRequest request, ClaimsPrincipal principal, UserManager<AppUser> users) =>
{
    var user = await users.GetUserAsync(principal); if (user is null) return Results.Unauthorized();
    user.DisplayName = request.DisplayName.Trim(); user.PreferredLanguage = request.Language == "ar" ? "ar" : "en"; user.HasCompletedOnboarding = true;
    user.ExperienceLevel = request.ExperienceLevel; user.Location = request.Location; user.DailyCareMinutes = request.DailyCareMinutes;
    await users.UpdateAsync(user); return Results.Ok(new { message = "Profile updated" });
}).RequireAuthorization();
app.MapPost("/api/account/delete", async (PasswordRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) =>
{
    var user = await users.GetUserAsync(principal);
    if (user is null) return Results.Unauthorized();
    if (!await users.CheckPasswordAsync(user, request.Password)) return Results.BadRequest(new { message = "Password did not match." });
    db.Notifications.RemoveRange(await db.Notifications.Where(x => x.UserId == user.Id).ToListAsync());
    db.PushSubscriptions.RemoveRange(await db.PushSubscriptions.Where(x => x.UserId == user.Id).ToListAsync());
    db.Gardens.RemoveRange(await db.Gardens.Where(x => x.UserId == user.Id).ToListAsync());
    await db.SaveChangesAsync();
    await users.DeleteAsync(user);
    return Results.NoContent();
}).RequireAuthorization();
app.MapPost("/api/auth/forgot-password", async (EmailRequest request, UserManager<AppUser> users, DevelopmentMailOutbox mail) =>
{
    var user = await users.FindByEmailAsync(request.Email);
    string? developmentResetLink = null;
    if (user is not null)
    {
        var token = await users.GeneratePasswordResetTokenAsync(user);
        developmentResetLink = $"{webOrigin}/#/reset-password?user={Uri.EscapeDataString(user.Id)}&token={Uri.EscapeDataString(token)}";
        mail.Add("Reset your Root2Rise password", developmentResetLink);
    }
    return Results.Ok(new { message = "If this email is registered, a reset link was added to the local Development inbox.", developmentResetLink = app.Environment.IsDevelopment() ? developmentResetLink : null });
});
app.MapPost("/api/auth/reset-password", async (ResetPasswordRequest request, UserManager<AppUser> users) =>
{
    var user = await users.FindByIdAsync(request.UserId); if (user is null) return Results.BadRequest();
    var result = await users.ResetPasswordAsync(user, request.Token, request.Password);
    return result.Succeeded ? Results.Ok() : Results.BadRequest(new { errors = result.Errors.Select(e => e.Description) });
});
app.MapGet("/api/dev/mail", (DevelopmentMailOutbox mail) => app.Environment.IsDevelopment() ? Results.Ok(mail.Items) : Results.NotFound());

app.MapGet("/api/catalog", async (AppDbContext db, string? q, string? category) =>
{
    var query = db.CatalogPlants.AsNoTracking().Where(x => x.IsActive);
    if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.Name.Contains(q) || x.ScientificName.Contains(q));
    if (!string.IsNullOrWhiteSpace(category) && category != "All") query = query.Where(x => x.Category == category);
    return Results.Ok(await query.OrderBy(x => x.Name).ToListAsync());
});
app.MapGet("/api/catalog/{id:int}", async (int id, AppDbContext db) => await db.CatalogPlants.FindAsync(id) is { } item ? Results.Ok(item) : Results.NotFound());
app.MapGet("/api/knowledge", async (AppDbContext db, string? category, string? language) =>
{
    var query = db.KnowledgeEntries.AsNoTracking().Where(x => x.IsPublished);
    if (!string.IsNullOrWhiteSpace(category) && category != "All") query = query.Where(x => x.Category == category);
    var entries = await query.OrderBy(x => x.Category).ThenBy(x => x.Title).ToListAsync();
    return Results.Ok(language == "ar" ? entries.Select(x => new { x.Id, x.Category, Title = x.ArabicTitle ?? x.Title, Content = x.ArabicContent ?? x.Content }) : entries.Select(x => new { x.Id, x.Category, Title = x.Title, Content = x.Content }));
});
app.MapPost("/api/catalog/{id:int}/suitability", async (int id, SuitabilityRequest request, AppDbContext db) =>
{
    var item = await db.CatalogPlants.FindAsync(id); return item is null ? Results.NotFound() : Results.Ok(new { status = GardenGuidance.Suitability(item, request.SunlightHours, request.SpaceType), soilMix = item.SoilMix, potSize = item.PotSize, plantingSeason = item.PlantingSeason, alternatives = await db.CatalogPlants.Where(x => x.Id != id).OrderBy(x => x.Name).Select(x => x.Name).Take(3).ToListAsync() });
});

app.MapGet("/api/dashboard", async (ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) =>
{
    var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized();
    var plants = await db.Plants.Include(x => x.Catalog).Where(x => x.UserId == u.Id).ToListAsync();
    var gardens = await db.Gardens.CountAsync(x => x.UserId == u.Id);
    var due = await db.CareRecords.CountAsync(x => x.UserId == u.Id && x.CompletedAt == null && x.DueAt.Date <= DateTime.UtcNow.Date);
    return Results.Ok(new { gardens, plants = plants.Count, healthy = plants.Count(x => x.HealthStatus == "Healthy"), attention = plants.Count(x => x.HealthStatus != "Healthy"), tasksToday = due, plantList = plants, notifications = await db.Notifications.Where(x => x.UserId == u.Id && x.ReadAt == null).CountAsync() });
}).RequireAuthorization();

app.MapGet("/api/gardens", async (ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); return u is null ? Results.Unauthorized() : Results.Ok(await db.Gardens.Where(x => x.UserId == u.Id).Include(x => x.Plants).ThenInclude(x => x.Catalog).ToListAsync()); }).RequireAuthorization();
app.MapPost("/api/gardens", async (GardenRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) =>
{
    var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized();
    var garden = new Garden { UserId = u.Id, Name = request.Name.Trim(), SpaceType = request.SpaceType, AreaSquareMeters = request.AreaSquareMeters, SunlightHours = request.SunlightHours, Location = request.Location };
    db.Gardens.Add(garden); await db.SaveChangesAsync(); return Results.Created($"/api/gardens/{garden.Id}", garden);
}).RequireAuthorization();
app.MapPut("/api/gardens/{id:int}", async (int id, GardenRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) =>
{
    var u = await users.GetUserAsync(principal); var g = await db.Gardens.FirstOrDefaultAsync(x => x.Id == id && x.UserId == u!.Id); if (g is null) return Results.NotFound();
    g.Name = request.Name.Trim(); g.SpaceType = request.SpaceType; g.AreaSquareMeters = request.AreaSquareMeters; g.SunlightHours = request.SunlightHours; g.Location = request.Location; await db.SaveChangesAsync(); return Results.Ok(g);
}).RequireAuthorization();
app.MapDelete("/api/gardens/{id:int}", async (int id, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); var g = await db.Gardens.FirstOrDefaultAsync(x => x.Id == id && x.UserId == u!.Id); if (g is null) return Results.NotFound(); db.Gardens.Remove(g); await db.SaveChangesAsync(); return Results.NoContent(); }).RequireAuthorization();

app.MapGet("/api/plants", async (ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); return u is null ? Results.Unauthorized() : Results.Ok(await db.Plants.Include(x => x.Catalog).Include(x => x.HealthRecords).Where(x => x.UserId == u.Id).OrderBy(x => x.Nickname).ToListAsync()); }).RequireAuthorization();
app.MapPost("/api/plants", async (AddPlantRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) =>
{
    var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized();
    if (!await db.Gardens.AnyAsync(g => g.Id == request.GardenId && g.UserId == u.Id) || !await db.CatalogPlants.AnyAsync(p => p.Id == request.CatalogPlantId)) return Results.BadRequest();
    var plant = new Plant { UserId = u.Id, GardenId = request.GardenId, CatalogPlantId = request.CatalogPlantId, Nickname = request.Nickname.Trim(), PlantedAt = request.PlantedAt, NextWatering = DateTime.UtcNow.AddDays(2) };
    db.Plants.Add(plant); await db.SaveChangesAsync();
    db.CareRecords.AddRange(new CareRecord { UserId = u.Id, PlantId = plant.Id, Title = "Watering check", Type = "Watering", DueAt = DateTime.UtcNow.AddDays(2) }, new CareRecord { UserId = u.Id, PlantId = plant.Id, Title = "Fertilizer check", Type = "Fertilizing", DueAt = DateTime.UtcNow.AddDays(14) });
    db.Notifications.AddRange(new AppNotification { UserId = u.Id, PlantId = plant.Id, Title = "Watering check", Message = $"Check soil moisture for {plant.Nickname}.", Category = "Watering", DueAt = DateTime.UtcNow.AddDays(2) }, new AppNotification { UserId = u.Id, PlantId = plant.Id, Title = "Fertilizer check", Message = $"Review feeding guidance for {plant.Nickname}.", Category = "Fertilizing", DueAt = DateTime.UtcNow.AddDays(14) });
    await db.SaveChangesAsync(); return Results.Created($"/api/plants/{plant.Id}", plant);
}).RequireAuthorization();
app.MapGet("/api/plants/{id:int}", async (int id, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); var p = await db.Plants.Include(x => x.Catalog).Include(x => x.CareRecords).Include(x => x.HealthRecords).FirstOrDefaultAsync(x => x.Id == id && x.UserId == u!.Id); return p is null ? Results.NotFound() : Results.Ok(p); }).RequireAuthorization();
app.MapDelete("/api/plants/{id:int}", async (int id, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); var p = await db.Plants.FirstOrDefaultAsync(x => x.Id == id && x.UserId == u!.Id); if (p is null) return Results.NotFound(); db.Plants.Remove(p); await db.SaveChangesAsync(); return Results.NoContent(); }).RequireAuthorization();

app.MapGet("/api/care", async (ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); return u is null ? Results.Unauthorized() : Results.Ok(await db.CareRecords.Where(x => x.UserId == u.Id).OrderBy(x => x.DueAt).ToListAsync()); }).RequireAuthorization();
app.MapPost("/api/care", async (CareRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) =>
{
    var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized(); if (!await db.Plants.AnyAsync(p => p.Id == request.PlantId && p.UserId == u.Id)) return Results.BadRequest();
    var item = new CareRecord { UserId = u.Id, PlantId = request.PlantId, Type = request.Type, Title = request.Title, DueAt = request.DueAt, Notes = request.Notes }; db.CareRecords.Add(item); await db.SaveChangesAsync();
    db.Notifications.Add(new AppNotification { UserId = u.Id, PlantId = item.PlantId, Title = item.Title, Message = $"{item.Type} reminder is due", Category = item.Type, DueAt = item.DueAt }); await db.SaveChangesAsync(); return Results.Created($"/api/care/{item.Id}", item);
}).RequireAuthorization();
app.MapPost("/api/care/{id:int}/complete", async (int id, CompleteCareRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); var c = await db.CareRecords.FirstOrDefaultAsync(x => x.Id == id && x.UserId == u!.Id); if (c is null) return Results.NotFound(); c.CompletedAt = DateTime.UtcNow; c.Notes = request.Notes ?? c.Notes; c.Amount = request.Amount; await db.SaveChangesAsync(); return Results.Ok(c); }).RequireAuthorization();

app.MapGet("/api/health-records", async (ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); return u is null ? Results.Unauthorized() : Results.Ok(await db.HealthRecords.Where(x => x.UserId == u.Id).OrderByDescending(x => x.RecordedAt).ToListAsync()); }).RequireAuthorization();
app.MapPost("/api/health-records", async (HealthRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized(); var p = await db.Plants.FirstOrDefaultAsync(x => x.Id == request.PlantId && x.UserId == u.Id); if (p is null) return Results.BadRequest(); var score = Math.Clamp(request.HealthScore, 0, 100); p.HealthScore = score; p.HealthStatus = request.Status; p.GrowthStage = request.GrowthStage; var h = new HealthRecord { UserId = u.Id, PlantId = p.Id, HealthScore = score, Status = request.Status, Symptoms = request.Symptoms, GrowthNote = request.GrowthNote }; db.HealthRecords.Add(h); await db.SaveChangesAsync(); return Results.Created($"/api/health-records/{h.Id}", h); }).RequireAuthorization();

app.MapGet("/api/diagnosis/history", async (ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); return u is null ? Results.Unauthorized() : Results.Ok(await db.Diagnoses.Where(x => x.UserId == u.Id).OrderByDescending(x => x.CreatedAt).ToListAsync()); }).RequireAuthorization();
app.MapPost("/api/diagnosis/demo", async (DemoDiagnosisRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) =>
{
    var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized();
    if (!await db.Plants.AnyAsync(p => p.Id == request.PlantId && p.UserId == u.Id)) return Results.BadRequest();
    var d = new DiagnosisRecord { UserId = u.Id, PlantId = request.PlantId, DemoIssue = request.DemoIssue, Symptoms = request.Symptoms ?? "Example symptoms shown for interface demonstration.", Guidance = "DEMO guidance only: isolate the plant, inspect care conditions, and consult trusted local guidance. No image was analyzed and this is not a diagnosis." };
    db.Diagnoses.Add(d); await db.SaveChangesAsync(); return Results.Created($"/api/diagnosis/history/{d.Id}", d);
}).RequireAuthorization();

app.MapGet("/api/soil-recommendations/status", async (IHttpClientFactory clients, CancellationToken cancellationToken) =>
{
    try
    {
        using var response = await clients.CreateClient("SoilModel").GetAsync("health", cancellationToken);
        return response.IsSuccessStatusCode
            ? Results.Ok(new { status = "connected", message = "Soil recommendation model is available." })
            : Results.Ok(new { status = "not_connected", message = "Soil recommendation model is not available. No results are generated." });
    }
    catch (HttpRequestException)
    {
        return Results.Ok(new { status = "not_connected", message = "Soil recommendation model is not connected yet. No results are generated." });
    }
    catch (TaskCanceledException)
    {
        return Results.Ok(new { status = "not_connected", message = "Soil recommendation model did not respond. No results are generated." });
    }
});
app.MapPost("/api/soil-recommendations", async (SoilRecommendationRequest request, IHttpClientFactory clients, CancellationToken cancellationToken) =>
{
    try
    {
        using var response = await clients.CreateClient("SoilModel").PostAsJsonAsync("predict", request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return Results.Content(body, "application/json", statusCode: (int)response.StatusCode);
    }
    catch (HttpRequestException)
    {
        return Results.Problem("Soil recommendation model is not connected. No crop was recommended.", statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch (TaskCanceledException)
    {
        return Results.Problem("Soil recommendation model timed out. No crop was recommended.", statusCode: StatusCodes.Status504GatewayTimeout);
    }
}).RequireAuthorization();

app.MapGet("/api/notifications", async (ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); return u is null ? Results.Unauthorized() : Results.Ok(await db.Notifications.Where(x => x.UserId == u.Id).OrderByDescending(x => x.DueAt).ToListAsync()); }).RequireAuthorization();
app.MapPost("/api/notifications/{id:int}/read", async (int id, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); var n = await db.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == u!.Id); if (n is null) return Results.NotFound(); n.ReadAt = DateTime.UtcNow; await db.SaveChangesAsync(); return Results.Ok(n); }).RequireAuthorization();
app.MapPost("/api/push/subscribe", async (PushRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized(); var existing = await db.PushSubscriptions.FirstOrDefaultAsync(x => x.Endpoint == request.Endpoint); if (existing is null) db.PushSubscriptions.Add(new PushSubscription { UserId = u.Id, Endpoint = request.Endpoint, P256dh = request.P256dh, Auth = request.Auth }); else { existing.UserId = u.Id; existing.P256dh = request.P256dh; existing.Auth = request.Auth; } await db.SaveChangesAsync(); return Results.Ok(); }).RequireAuthorization();
app.MapDelete("/api/push/subscribe", async (ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized(); var list = await db.PushSubscriptions.Where(x => x.UserId == u.Id).ToListAsync(); db.PushSubscriptions.RemoveRange(list); await db.SaveChangesAsync(); return Results.NoContent(); }).RequireAuthorization();
app.MapGet("/api/push/public-key", (VapidSettings vapid) => Results.Ok(new { publicKey = vapid.PublicKey }));

app.MapGet("/api/weather", async (ClaimsPrincipal principal, UserManager<AppUser> users) =>
{
    var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized();
    var latitude = 0d; var longitude = 0d;
    try
    {
        using var client = new HttpClient(); client.Timeout = TimeSpan.FromSeconds(8);
        if (!TryCoordinates(u.Location, out latitude, out longitude))
        {
            if (string.IsNullOrWhiteSpace(u.Location)) return Results.Ok(new { available = false, message = "Set a city or coordinates in your profile. Weather uses Open-Meteo and needs internet access." });
            using var geocode = await client.GetStreamAsync($"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(u.Location)}&count=1&language=en&format=json");
            using var result = await System.Text.Json.JsonDocument.ParseAsync(geocode);
            if (!result.RootElement.TryGetProperty("results", out var matches) || matches.GetArrayLength() == 0) return Results.Ok(new { available = false, message = "We could not find that place. Try city name or latitude,longitude." });
            latitude = matches[0].GetProperty("latitude").GetDouble(); longitude = matches[0].GetProperty("longitude").GetDouble();
        }
        var url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&longitude={longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&current=temperature_2m,relative_humidity_2m,precipitation,weather_code&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max&forecast_days=7&timezone=auto";
        var data = await client.GetFromJsonAsync<object>(url); return Results.Ok(new { available = true, data });
    }
    catch { return Results.Ok(new { available = false, message = "Weather is temporarily unavailable. Your local garden records remain available." }); }
}).RequireAuthorization();

app.MapPost("/api/assistant", async (AssistantRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) =>
{
    var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized();
    var plants = await db.Plants.Where(x => x.UserId == u.Id).ToListAsync();
    var answer = GardenGuidance.AssistantReply(request.Message, plants, request.Language == "ar" || u.PreferredLanguage == "ar");
    return Results.Ok(new { answer, mode = "local knowledge guide", note = "Guidance is generated locally from simple rules and your saved plant list; it is not an external AI service." });
}).RequireAuthorization();

app.MapGet("/api/harvests", async (ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); return u is null ? Results.Unauthorized() : Results.Ok(await db.Harvests.Where(x => x.UserId == u.Id).OrderByDescending(x => x.HarvestedAt).ToListAsync()); }).RequireAuthorization();
app.MapPost("/api/harvests", async (HarvestRequest request, ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); if (u is null || !await db.Plants.AnyAsync(p => p.Id == request.PlantId && p.UserId == u.Id)) return Results.BadRequest(); var h = new HarvestRecord { UserId = u.Id, PlantId = request.PlantId, Quantity = request.Quantity, Unit = request.Unit, Notes = request.Notes, HarvestedAt = request.HarvestedAt }; db.Harvests.Add(h); await db.SaveChangesAsync(); return Results.Created($"/api/harvests/{h.Id}", h); }).RequireAuthorization();
app.MapGet("/api/reports/seasonal", async (ClaimsPrincipal principal, AppDbContext db, UserManager<AppUser> users) => { var u = await users.GetUserAsync(principal); if (u is null) return Results.Unauthorized(); var from = DateTime.UtcNow.AddMonths(-3); var health = await db.HealthRecords.Where(h => h.UserId == u.Id && h.RecordedAt >= from).Join(db.Plants, h => h.PlantId, p => p.Id, (h, p) => new { p.Nickname, h.HealthScore, h.Status, h.RecordedAt }).OrderBy(x => x.RecordedAt).ToListAsync(); return Results.Ok(new { careCompleted = await db.CareRecords.CountAsync(x => x.UserId == u.Id && x.CompletedAt >= from), careDue = await db.CareRecords.CountAsync(x => x.UserId == u.Id && x.CompletedAt == null), harvests = await db.Harvests.Where(x => x.UserId == u.Id && x.HarvestedAt >= from).ToListAsync(), plantHealth = health, periodStart = from, periodEnd = DateTime.UtcNow }); }).RequireAuthorization();

app.MapGet("/api/admin/overview", async (AppDbContext db) => Results.Ok(new { catalogPlants = await db.CatalogPlants.CountAsync(), knowledgeEntries = await db.KnowledgeEntries.CountAsync(), calendarEntries = await db.CalendarEntries.CountAsync(), userPlants = await db.Plants.CountAsync() })).RequireAuthorization("Admin");
app.MapGet("/api/admin/catalog", async (AppDbContext db) => await db.CatalogPlants.OrderBy(x => x.Name).ToListAsync()).RequireAuthorization("Admin");
app.MapPost("/api/admin/catalog", async (CatalogPlant item, AppDbContext db) => { if (item.Id == 0) db.CatalogPlants.Add(item); else db.CatalogPlants.Update(item); await db.SaveChangesAsync(); return Results.Ok(item); }).RequireAuthorization("Admin");
app.MapDelete("/api/admin/catalog/{id:int}", async (int id, AppDbContext db) => { var p = await db.CatalogPlants.FindAsync(id); if (p is null) return Results.NotFound(); p.IsActive = false; await db.SaveChangesAsync(); return Results.NoContent(); }).RequireAuthorization("Admin");
app.MapGet("/api/admin/knowledge", async (AppDbContext db) => await db.KnowledgeEntries.OrderBy(x => x.Category).ToListAsync()).RequireAuthorization("Admin");
app.MapPost("/api/admin/knowledge", async (KnowledgeEntry item, AppDbContext db) => { if (item.Id == 0) db.KnowledgeEntries.Add(item); else db.KnowledgeEntries.Update(item); await db.SaveChangesAsync(); return Results.Ok(item); }).RequireAuthorization("Admin");
app.MapDelete("/api/admin/knowledge/{id:int}", async (int id, AppDbContext db) => { var x = await db.KnowledgeEntries.FindAsync(id); if (x is null) return Results.NotFound(); db.KnowledgeEntries.Remove(x); await db.SaveChangesAsync(); return Results.NoContent(); }).RequireAuthorization("Admin");
app.MapGet("/api/admin/calendar", async (AppDbContext db) => await db.CalendarEntries.OrderBy(x => x.Month).ToListAsync()).RequireAuthorization("Admin");
app.MapPost("/api/admin/calendar", async (CalendarEntry item, AppDbContext db) => { if (item.Id == 0) db.CalendarEntries.Add(item); else db.CalendarEntries.Update(item); await db.SaveChangesAsync(); return Results.Ok(item); }).RequireAuthorization("Admin");
app.MapDelete("/api/admin/calendar/{id:int}", async (int id, AppDbContext db) => { var x = await db.CalendarEntries.FindAsync(id); if (x is null) return Results.NotFound(); db.CalendarEntries.Remove(x); await db.SaveChangesAsync(); return Results.NoContent(); }).RequireAuthorization("Admin");

if (Directory.Exists(app.Environment.WebRootPath)) app.MapFallbackToFile("index.html");
app.MapGet("/", () => Results.Ok(new { status = "ok", message = "Root2Rise is live" }));
app.Run();

static bool TryCoordinates(string? location, out double latitude, out double longitude)
{
    latitude = longitude = 0;
    if (string.IsNullOrWhiteSpace(location)) return false;
    var pair = location.Split(',', StringSplitOptions.TrimEntries);
    return pair.Length == 2 && double.TryParse(pair[0], System.Globalization.CultureInfo.InvariantCulture, out latitude) && double.TryParse(pair[1], System.Globalization.CultureInfo.InvariantCulture, out longitude) && latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180;
}

public partial class Program;

public sealed record RegisterRequest(string Name, string Email, string Password, string? Language);
public sealed record LoginRequest(string Email, string Password, bool RememberMe = false);
public sealed record ConfirmRequest(string UserId, string Token);
public sealed record EmailRequest(string Email);
public sealed record ResetPasswordRequest(string UserId, string Token, string Password);
public sealed record ProfileRequest(string DisplayName, string Language, string ExperienceLevel, string? Location, int? DailyCareMinutes);
public sealed record GardenRequest(string Name, string SpaceType, double AreaSquareMeters, int SunlightHours, string? Location);
public sealed record SuitabilityRequest(int SunlightHours, string SpaceType);
public sealed record AddPlantRequest(int GardenId, int CatalogPlantId, string Nickname, DateTime PlantedAt);
public sealed record CareRequest(int PlantId, string Type, string Title, DateTime DueAt, string? Notes);
public sealed record CompleteCareRequest(string? Notes, string? Amount);
public sealed record HealthRequest(int PlantId, int HealthScore, string Status, string GrowthStage, string? Symptoms, string? GrowthNote);
public sealed record DemoDiagnosisRequest(int PlantId, string DemoIssue, string? Symptoms);
public sealed record PushRequest(string Endpoint, string P256dh, string Auth);
public sealed record AssistantRequest(string Message, string? Language);
public sealed record HarvestRequest(int PlantId, DateTime HarvestedAt, double Quantity, string Unit, string? Notes);
public sealed record PasswordRequest(string Password);
public sealed record SoilRecommendationRequest(
    [property: JsonPropertyName("N")] double N,
    [property: JsonPropertyName("P")] double P,
    [property: JsonPropertyName("K")] double K,
    [property: JsonPropertyName("temperature")] double Temperature,
    [property: JsonPropertyName("humidity")] double Humidity,
    [property: JsonPropertyName("ph")] double Ph,
    [property: JsonPropertyName("rainfall")] double Rainfall);
