using Microsoft.Extensions.Options;
using Npgsql;

namespace CookieJar.Server.Services;

/// <summary>
/// With <see cref="LevelChangeMode.Postgres"/>: each replica listens for the level changes of all
/// replicas and passes them to its own SSE clients.
/// </summary>
public class LevelChangeListener(
    IConfiguration configuration,
    IOptions<CookieJarOptions> options,
    CookieJarService cookieJarService,
    ILogger<LevelChangeListener> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (options.Value.LevelChanges != LevelChangeMode.Postgres)
            return;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var connection = new NpgsqlConnection(configuration.GetConnectionString("cookiejardb"));
                await connection.OpenAsync(stoppingToken);
                connection.Notification += (_, e) => cookieJarService.Broadcast(int.Parse(e.Payload));

                await using (var listen = new NpgsqlCommand($"LISTEN {CookieJarService.LevelChannel}", connection))
                    await listen.ExecuteNonQueryAsync(stoppingToken);
                logger.LogInformation("Listening for level changes");

                while (true)
                    await connection.WaitAsync(stoppingToken);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                logger.LogWarning(e, "The level change listener failed. It starts again in 2 s");
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
        }
    }
}
