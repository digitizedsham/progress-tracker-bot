namespace ProgressTrackerBot.Host.Common.SvgToPngConverter;

internal interface ISvgToPngConverter
{
    public byte[] Convert(string svg);
}