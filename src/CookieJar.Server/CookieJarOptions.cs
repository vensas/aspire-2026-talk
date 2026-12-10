namespace CookieJar.Server;

public record CookieJarOptions
{
    public const string SectionName = "CookieJar";
    public int Capacity { get; init; } = 100;

    /// <summary>
    /// How a replica learns about a new level. <see cref="LevelChangeMode.Local"/> only tells its own
    /// SSE clients (the bug with 2 replicas). <see cref="LevelChangeMode.Postgres"/> sends each change
    /// through PostgreSQL NOTIFY, so every replica tells its clients.
    /// </summary>
    public LevelChangeMode LevelChanges { get; init; } = LevelChangeMode.Local;
}

public enum LevelChangeMode
{
    Local,
    Postgres,
}
