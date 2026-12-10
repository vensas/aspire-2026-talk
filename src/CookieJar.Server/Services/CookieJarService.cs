using System.Threading.Channels;
using CookieJar.Server.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CookieJar.Server.Services;

public class CookieJarService(
    IDbContextFactory<CookieJarDbContext> dbFactory,
    IOptionsMonitor<CookieJarOptions> options,
    ILogger<CookieJarService> logger)
{
    public const string LevelChannel = "cookie_level";

    private readonly List<Channel<int>> _subscribers = [];
    private readonly Lock _lock = new();

    public async Task<int> GetLevelAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var state = await db.CookieJarStates.FirstAsync();
        return state.Level;
    }

    public Task<int> TakeCookieAsync(int amount = 5) =>
        ChangeLevelAsync(level => Math.Max(0, level - amount), "Cookie taken, level now {Level}");

    public Task<int> RefillAsync() =>
        ChangeLevelAsync(_ => options.CurrentValue.Capacity, "Cookie jar refilled to {Level}");

    private async Task<int> ChangeLevelAsync(Func<int, int> change, string logMessage)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var mode = options.CurrentValue.LevelChanges;

        // The retry strategy of the DbContext needs the transaction inside ExecuteAsync
        var level = await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            // The row lock keeps the changes of both replicas in order
            await using var tx = await db.Database.BeginTransactionAsync();
            var state = await db.CookieJarStates
                .FromSql($"""SELECT * FROM "CookieJarStates" WHERE "Id" = 1 FOR UPDATE""")
                .AsTracking()
                .SingleAsync();
            state.Level = change(state.Level);
            state.LastUpdated = DateTime.UtcNow;
            await db.SaveChangesAsync();

            if (mode == LevelChangeMode.Postgres)
            {
                // Sent on commit to every replica — LevelChangeListener passes it to the SSE clients
                await db.Database.ExecuteSqlAsync($"SELECT pg_notify({LevelChannel}, {state.Level.ToString()})");
            }

            await tx.CommitAsync();
            return state.Level;
        });

        logger.LogInformation(logMessage, level);

        if (mode == LevelChangeMode.Local)
            Broadcast(level); // Only the SSE clients of this replica

        return level;
    }

    public Channel<int> Subscribe()
    {
        var channel = Channel.CreateUnbounded<int>();
        lock (_lock) _subscribers.Add(channel);
        return channel;
    }

    public void Unsubscribe(Channel<int> channel)
    {
        lock (_lock) _subscribers.Remove(channel);
        channel.Writer.TryComplete();
    }

    public void Broadcast(int level)
    {
        lock (_lock)
        {
            foreach (var channel in _subscribers)
                channel.Writer.TryWrite(level);
        }
    }
}
