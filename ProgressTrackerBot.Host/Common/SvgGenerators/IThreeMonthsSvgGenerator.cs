using ProgressTrackerBot.Host.Entities.Tracks;

namespace ProgressTrackerBot.Host.Common.SvgGenerators;

internal interface IThreeMonthsSvgGenerator
{
    public string Generate(string trackName, DateOnly processingDayDate, TrackMonth previousMonth, TrackMonth currentMonth, TrackMonth nextMonth);
}