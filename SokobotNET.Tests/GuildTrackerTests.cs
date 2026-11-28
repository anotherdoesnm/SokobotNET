using Xunit;

public class GuildTrackerTests
{
    [Fact]
    public void CountsDistinctGuilds()
    {
        var tracker = new GuildTracker();
        tracker.Add(1);
        tracker.Add(2);
        tracker.Add(2); // gateway can repeat a guild on reconnect
        Assert.Equal(2L, tracker.Count);
    }

    [Fact]
    public void IgnoresDmPseudoGuild()
    {
        var tracker = new GuildTracker();
        tracker.Add(0);
        Assert.Equal(0L, tracker.Count);
    }

    [Fact]
    public void RemoveDropsOnlyThatGuild()
    {
        var tracker = new GuildTracker();
        tracker.Add(1);
        tracker.Add(2);
        tracker.Remove(1);
        Assert.Equal(1L, tracker.Count);
        Assert.False(tracker.Contains(1));
        Assert.True(tracker.Contains(2));
    }

    [Fact]
    public void RemovingAnUnknownGuildIsHarmless()
    {
        var tracker = new GuildTracker();
        tracker.Add(1);
        tracker.Remove(99);
        Assert.Equal(1L, tracker.Count);
    }

    [Fact]
    public void SnapshotIsIndependentOfLaterChanges()
    {
        var tracker = new GuildTracker();
        tracker.Add(1);
        tracker.Add(2);
        var snapshot = tracker.Snapshot();
        tracker.Remove(1);
        Assert.Equal(2, snapshot.Length);
        Assert.Equal(1L, tracker.Count);
    }
}
