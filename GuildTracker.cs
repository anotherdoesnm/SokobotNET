using System.Collections.Generic;

/// <summary>
/// The guilds the bot is in right now, as the gateway reports them.
///
/// The database keeps every guild the bot has ever seen (that is what `first_seen` is
/// for), so it cannot answer "how many communities are we in today". This tracker can:
/// the gateway sends <c>GuildAvailable</c>/<c>GuildJoined</c> when a guild shows up and
/// <c>GuildLeft</c> when the bot is actually removed. A guild that merely goes down
/// arrives as <c>GuildUnavailable</c> and keeps its slot, which is why the caller must
/// not remove on that event.
///
/// Gateway callbacks arrive on different threads, so every access takes the lock.
/// </summary>
public sealed class GuildTracker
{
    private readonly object _lock = new();
    private readonly HashSet<ulong> _guilds = new();

    public void Add(ulong guildId)
    {
        if (guildId == 0) return; // DMs are not a guild
        lock (_lock) _guilds.Add(guildId);
    }

    public void Remove(ulong guildId)
    {
        lock (_lock) _guilds.Remove(guildId);
    }

    public bool Contains(ulong guildId)
    {
        lock (_lock) return _guilds.Contains(guildId);
    }

    public long Count
    {
        get { lock (_lock) return _guilds.Count; }
    }

    public ulong[] Snapshot()
    {
        lock (_lock)
        {
            var copy = new ulong[_guilds.Count];
            _guilds.CopyTo(copy);
            return copy;
        }
    }
}
