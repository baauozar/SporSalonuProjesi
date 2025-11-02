using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SporSalonuProjesi.Data;
using SporSalonuProjesi.Data.Entities;
using SporSalonuProjesi.Seed;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<ApplicationDbContext>();

// Identity sistemi (parola ayarlarıyla birlikte)
// SADECE BİR KEZ ÇAĞIRILIYOR
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // PDF'teki "sau" şifresinin çalışması için kuralları gevşet
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Identity UI için gerekli

var app = builder.Build();

// ----- Seed'i BURADA çağır -----
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    logger.LogInformation("=== DATABASE INITIALIZATION STARTED ===");

    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        // Check database connection
        var canConnect = await context.Database.CanConnectAsync();
        logger.LogInformation($"Can connect to database: {canConnect}");

        if (!canConnect)
        {
            logger.LogError("Cannot connect to database! Check your connection string.");
            return;
        }

        // Check and apply migrations
        var pendingMigrations = context.Database.GetPendingMigrations().ToList();
        logger.LogInformation($"Pending migrations count: {pendingMigrations.Count}");

        if (pendingMigrations.Any())
        {
            logger.LogInformation("Applying migrations...");
            foreach (var migration in pendingMigrations)
            {
                logger.LogInformation($"  - {migration}");
            }
            await context.Database.MigrateAsync();
            logger.LogInformation("✓ Migrations applied successfully");
        }

        // Run seed
        logger.LogInformation("Starting seed data initialization...");
        await SeedData.Initialize(services);
        logger.LogInformation("✓ Seed data initialization completed");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "✗ CRITICAL ERROR during database initialization");
        // Don't swallow the exception in development
        if (app.Environment.IsDevelopment())
        {
            throw;
        }
    }

    logger.LogInformation("=== DATABASE INITIALIZATION COMPLETED ===");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // Identity UI için gerekli

app.Run();

