namespace ProgressTrackerBot.Host.Entities.Tracks;

internal class TrackMonth
{
    public long TrackId { get; set; }

    public short Year { get; set; }
    
    public short Month { get; set; }

    public short[] Days { get; set; } = [];
}