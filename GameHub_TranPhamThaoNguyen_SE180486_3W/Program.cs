using BLL.Config;
using BLL.Services;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using DAL.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContext<DAL.GameDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 1. Bind CloudinarySettings từ appsettings.json
builder.Services.Configure<CloudinarySettings>(
    builder.Configuration.GetSection("CloudinarySettings"));

// 2. Đăng ký Cloudinary Account và Cloudinary object vào DI
builder.Services.AddSingleton(provider =>
{
    var logger = provider.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("=== CONFIGURING CLOUDINARY ===");

    var cloudinarySettings = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<CloudinarySettings>>().Value;

    // Log configuration details (without sensitive data)
    logger.LogInformation($"CloudName: {cloudinarySettings.CloudName}");
    logger.LogInformation($"ApiKey: {(string.IsNullOrEmpty(cloudinarySettings.ApiKey) ? "NOT SET" : $"{cloudinarySettings.ApiKey.Substring(0, Math.Min(4, cloudinarySettings.ApiKey.Length))}****")}");
    logger.LogInformation($"ApiSecret: {(string.IsNullOrEmpty(cloudinarySettings.ApiSecret) ? "NOT SET" : "****SET****")}");

    if (string.IsNullOrEmpty(cloudinarySettings.CloudName) ||
        string.IsNullOrEmpty(cloudinarySettings.ApiKey) ||
        string.IsNullOrEmpty(cloudinarySettings.ApiSecret))
    {
        logger.LogError("❌ Cloudinary settings are missing or incomplete!");
        throw new InvalidOperationException("Cloudinary configuration is incomplete");
    }

    var account = new Account(
        cloudinarySettings.CloudName,
        cloudinarySettings.ApiKey,
        cloudinarySettings.ApiSecret);

    var cloudinary = new Cloudinary(account);
    cloudinary.Api.Secure = true;

    logger.LogInformation($"✅ Cloudinary instance created successfully");
    logger.LogInformation($"Secure: {cloudinary.Api.Secure}");

    return cloudinary;
});

// 3. Đăng ký Service upload file
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<IGameMediaRepository, GameMediaRepository>();
builder.Services.AddScoped<IGameFileRepository, GameFileRepository>();
builder.Services.AddScoped<IGameUploadService, GameUploadService>();

builder.Services.AddDistributedMemoryCache(); // Cho session
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/AccessDenied";
    });

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

builder.Services.AddAuthorization();
builder.Services.AddSignalR();

var app = builder.Build();

// Test Cloudinary connection after app is built
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var cloudinary = scope.ServiceProvider.GetRequiredService<Cloudinary>();

    logger.LogInformation("=== TESTING CLOUDINARY CONNECTION ===");

    try
    {
        // Test connection by calling Cloudinary API
        var pingResult = await cloudinary.PingAsync();

        if (pingResult.StatusCode == System.Net.HttpStatusCode.OK)
        {
            logger.LogInformation("✅ Successfully connected to Cloudinary!");
            logger.LogInformation($"Response: {pingResult.JsonObj}");
        }
        else
        {
            logger.LogWarning($"⚠️ Cloudinary ping returned status: {pingResult.StatusCode}");
            logger.LogWarning($"Error: {pingResult.Error?.Message}");
        }

        // Get account details
        var usage = await cloudinary.GetUsageAsync();
        if (usage.StatusCode == System.Net.HttpStatusCode.OK)
        {
            logger.LogInformation("=== CLOUDINARY ACCOUNT INFO ===");
            logger.LogInformation($"Plan: {usage.Plan}");
            logger.LogInformation($"Resources Used: {usage.Resources}");
            logger.LogInformation($"Credits Used: {usage.Credits}");
            logger.LogInformation($"Bandwidth Used: {usage.Bandwidth} bytes");
            logger.LogInformation($"Storage Used: {usage.Storage} bytes");
            logger.LogInformation($"Last Updated: {usage.LastUpdated}");
        }
        else
        {
            logger.LogWarning($"⚠️ Could not retrieve account usage: {usage.Error?.Message}");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ Failed to connect to Cloudinary");
        logger.LogError($"Exception: {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapRazorPages();
//app.MapHub<GameHub>("/gamehub");

app.MapGet("/", context =>
{
    context.Response.Redirect("/Register");
    return Task.CompletedTask;
});

app.Run();