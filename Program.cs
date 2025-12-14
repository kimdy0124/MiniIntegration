using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MiniIntegration.Data;
using MiniIntegration.Integration;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        // Load configuration from appsettings.json
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((context, services) =>
    {
        var integrationSection = context.Configuration.GetSection("Integration");

        var runMode = integrationSection["RunMode"] ?? "Mock";
        var dbPath = integrationSection["DbPath"] ?? "integration.db";

        var maxRetry = 3;
        if (int.TryParse(integrationSection["MaxRetry"], out var parsedRetry))
            maxRetry = parsedRetry;

        // Register EF Core DbContext
        // SQLite is used for quick local setup (file-based DB).
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite($"Data Source={dbPath}");
        });

        // Register HttpClient factory for outbound API calls
        services.AddHttpClient();

        // Register PowerSchool client (source system)
        services.AddTransient<IPowerSchoolClient>(sp =>
        {
            var factory = sp.GetRequiredService<IHttpClientFactory>();
            var http = factory.CreateClient();
            var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<PowerSchoolClient>>();

            // In a real implementation, you'd set BaseAddress + auth headers here.
            return new PowerSchoolClient(http, logger, runMode);
        });

        // Register Brightspace client (target system)
        services.AddTransient<IBrightspaceClient>(sp =>
        {
            var factory = sp.GetRequiredService<IHttpClientFactory>();
            var http = factory.CreateClient();
            var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<BrightspaceClient>>();

            return new BrightspaceClient(http, logger, maxRetry, runMode);
        });

        // Register the orchestration service that runs the sync
        services.AddTransient<SyncService>();
    })
    .Build();

// Run a single sync cycle for demo purposes
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Create DB + tables if they don't exist (demo-friendly approach).
    // In production, use migrations instead of EnsureCreated.
    await db.Database.EnsureCreatedAsync();

    var sync = scope.ServiceProvider.GetRequiredService<SyncService>();
    await sync.RunOnceAsync(CancellationToken.None);
}
