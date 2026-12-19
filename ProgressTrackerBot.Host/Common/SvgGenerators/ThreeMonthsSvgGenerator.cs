using System.Security;
using System.Text;
using ProgressTrackerBot.Host.Entities.Tracks;

namespace ProgressTrackerBot.Host.Common.SvgGenerators;

internal class ThreeMonthsSvgGenerator : IThreeMonthsSvgGenerator
{
    /// <summary> Ширина svg. </summary>
    private const int Width = 700;

    /// <summary> Высота svg. </summary>
    private const int Height = 400;

    public string Generate(string trackName, DateOnly processingDayDate, TrackMonth previousMonth, TrackMonth currentMonth, TrackMonth nextMonth)
    {
        var result = $@"<svg xmlns=""http://www.w3.org/2000/svg"" width=""{Width}"" height=""{Height}"" viewBox=""0 0 {Width} {Height}"">
                        <style>
                            {SvgConstants.LabelsConstants.LabelClass}
                        </style>
                        <!-- Задний фон -->
                        <rect width=""100%"" height=""100%"" fill=""{SvgConstants.BackgroundConstants.BackgroundColor}""/>
                        <!-- Заголовок -->
                        <text {SvgConstants.HeaderConstants.HeaderParams}>
                            {SecurityElement.Escape(ShortenTrackName(trackName))} 
                        </text>
                        <!-- Группа с месяцами -->
                            {MonthsGroup(processingDayDate, previousMonth, currentMonth, nextMonth)}
                        <text {SvgConstants.LinkConstants.LinkParams}>
                            t.me/progtrack_bot
                        </text>
                        </svg>";
        return result;
    }

    private static string MonthsGroup(DateOnly processingDayDate, TrackMonth previousMonth, TrackMonth currentMonth, TrackMonth nextMonth)
    {
        var previousMonthGroup = PreviousMonth(previousMonth);
        var currentMonthGroup = CurrentMonth(processingDayDate, currentMonth, previousMonthGroup.offset);
        var nextMonthGroup = NextMonth(processingDayDate, nextMonth, currentMonthGroup.offset);

        var result = $@"<!-- Центрируем группу посередине svg -->
                        <g transform=""translate({(Width - nextMonthGroup.offset) / 2}, {SvgConstants.CommonGroupConstants.CommonGroupYTranslate})"">
                            <!-- Подписи дней недели -->
                            <g transform=""translate(0, {SvgConstants.LabelsConstants.DaysOfWeekLabelsYTranslate})""> 
                                <text class=""label"" x=""0"" y=""0"">Пн</text> 
                                <text class=""label"" x=""0"" y=""{SvgConstants.CellConstants.CellOffset * 1}"">Вт</text> 
                                <text class=""label"" x=""0"" y=""{SvgConstants.CellConstants.CellOffset * 2}"">Ср</text> 
                                <text class=""label"" x=""0"" y=""{SvgConstants.CellConstants.CellOffset * 3}"">Чт</text> 
                                <text class=""label"" x=""0"" y=""{SvgConstants.CellConstants.CellOffset * 4}"">Пт</text> 
                                <text class=""label"" x=""0"" y=""{SvgConstants.CellConstants.CellOffset * 5}"">Сб</text> 
                                <text class=""label"" x=""0"" y=""{SvgConstants.CellConstants.CellOffset * 6}"">Вс</text>
                            </g>
                            {previousMonthGroup.svg}
                            {currentMonthGroup.svg}
                            {nextMonthGroup.svg}
                        </g>";

        return result;
    }

    private static (string svg, int offset) PreviousMonth(TrackMonth previousMonth)
    {
        var x = 0;
        var dayCellsSvg = new StringBuilder();
        var daysInPreviousMonth = DateTime.DaysInMonth(previousMonth.Year, previousMonth.Month);
        var firstDayOfPreviousMonth = DateOnly.FromDateTime(new DateTime(previousMonth.Year, previousMonth.Month, 1));
        for (var i = 0; i < daysInPreviousMonth; i++)
        {
            var day = firstDayOfPreviousMonth.AddDays(i);
            var y = GetYOffsetByDayOfWeek(day.DayOfWeek);
            
            dayCellsSvg.AppendLine($"<rect fill=\"{GetCellColor(previousMonth.Days.ElementAtOrDefault(i))}\" x=\"{x}\" y=\"{y}\" width=\"{SvgConstants.CellConstants.CellSize}\" height=\"{SvgConstants.CellConstants.CellSize}\" rx=\"{SvgConstants.CellConstants.CellRadius}\"/>");

            if (day.DayOfWeek == DayOfWeek.Sunday)
            {
                x += SvgConstants.CellConstants.CellOffset;
            }
        }
        
        var widthOfGroup = GetGroupWidth(GetCalendarWeeksInMonth(previousMonth.Year, previousMonth.Month));
        var result = $@"<g transform=""translate({SvgConstants.MonthGroupsConstants.PreviousMonthGroupXTranslate}, {SvgConstants.MonthGroupsConstants.MonthGroupYTranslate})""> 
                            <!-- Подпись месяца -->
                            <text class=""label"" x=""{widthOfGroup / 2}"" y=""{SvgConstants.LabelsConstants.MonthLabelsYTranslate}"" text-anchor=""middle"" dominant-baseline=""central"">
                                {GetMonthLabel(previousMonth.Month, previousMonth.Year)}
                            </text>
                            {dayCellsSvg}
                        </g>";

        var offset = SvgConstants.MonthGroupsConstants.PreviousMonthGroupXTranslate + widthOfGroup;
        return (result, offset);
    }

    private static (string svg, int offset) CurrentMonth(DateOnly processingDayDate, TrackMonth currentMonth, int previousMonthGroupOffset)
    {
        var x = 0;
        var dayCellsSvg = new StringBuilder();
        var daysInCurrentMonth = DateTime.DaysInMonth(processingDayDate.Year, processingDayDate.Month);
        var firstDayOfCurrentMonth = DateOnly.FromDateTime(new DateTime(processingDayDate.Year, processingDayDate.Month, 1));
        for (var i = 0; i < daysInCurrentMonth; i++)
        {
            var day = firstDayOfCurrentMonth.AddDays(i);
            var y = GetYOffsetByDayOfWeek(day.DayOfWeek);
            
            if (processingDayDate == day)
            {
                dayCellsSvg.AppendLine(
                    $"<rect fill=\"{GetCellColor(currentMonth.Days.ElementAtOrDefault(i))}\" x=\"{x}\" y=\"{y}\" width=\"{SvgConstants.CellConstants.CellSize}\" height=\"{SvgConstants.CellConstants.CellSize}\" rx=\"{SvgConstants.CellConstants.CellRadius}\" stroke=\"{SvgConstants.CellConstants.GoldenStrokeColor}\" stroke-width=\"{SvgConstants.CellConstants.GoldenStrokeWidth}\"/>");
            }
            else
            {
                dayCellsSvg.AppendLine(
                    $"<rect fill=\"{GetCellColor(currentMonth.Days.ElementAtOrDefault(i))}\" x=\"{x}\" y=\"{y}\" width=\"{SvgConstants.CellConstants.CellSize}\" height=\"{SvgConstants.CellConstants.CellSize}\" rx=\"{SvgConstants.CellConstants.CellRadius}\"/>");
            }

            if (day.DayOfWeek == DayOfWeek.Sunday)
            {
                x += SvgConstants.CellConstants.CellOffset;
            }
        }

        int translateX;
        var lastDayOfPreviousMonth = firstDayOfCurrentMonth.AddDays(-1);
        if (lastDayOfPreviousMonth.DayOfWeek == DayOfWeek.Sunday)
        {
            translateX = previousMonthGroupOffset + SvgConstants.CellConstants.CellDistance;
        }
        else
        {
            translateX = previousMonthGroupOffset - SvgConstants.CellConstants.CellSize;
        }

        var widthOfGroup = GetGroupWidth(GetCalendarWeeksInMonth(currentMonth.Year, currentMonth.Month));
        var result = $@"<g transform=""translate({translateX}, {SvgConstants.MonthGroupsConstants.MonthGroupYTranslate})"">
                            <!-- Подпись месяца -->
                            <text class=""label"" x=""{widthOfGroup / 2}"" y=""{SvgConstants.LabelsConstants.MonthLabelsYTranslate}"" text-anchor=""middle"" dominant-baseline=""central"">
                                {GetMonthLabel(currentMonth.Month, currentMonth.Year)}
                            </text>
                            {dayCellsSvg}
                        </g>";

        var offset = translateX + widthOfGroup;
        return (result, offset);
    }

    private static (string svg, int offset) NextMonth(DateOnly processingDayDate, TrackMonth nextMonth, int currentMonthOffset)
    {
        var x = 0;
        var dayCellsSvg = new StringBuilder();
        var firstDayOfNextMonth = DateOnly.FromDateTime(new DateTime(processingDayDate.Year, processingDayDate.Month, 1).AddMonths(1));
        var daysInNextMonth = DateTime.DaysInMonth(firstDayOfNextMonth.Year, firstDayOfNextMonth.Month);
        for (var i = 0; i < daysInNextMonth; i++)
        {
            var day = firstDayOfNextMonth.AddDays(i);
            var y = GetYOffsetByDayOfWeek(day.DayOfWeek);
            
            dayCellsSvg.AppendLine($"<rect fill=\"{GetCellColor(nextMonth.Days.ElementAtOrDefault(i))}\" x=\"{x}\" y=\"{y}\" width=\"{SvgConstants.CellConstants.CellSize}\" height=\"{SvgConstants.CellConstants.CellSize}\" rx=\"{SvgConstants.CellConstants.CellRadius}\"/>");

            if (day.DayOfWeek == DayOfWeek.Sunday)
            {
                x += SvgConstants.CellConstants.CellOffset;
            }
        }
        
        int translateX;
        var lastDayOfCurrentMonth = firstDayOfNextMonth.AddDays(-1);
        if (lastDayOfCurrentMonth.DayOfWeek == DayOfWeek.Sunday)
        {
            translateX = currentMonthOffset + SvgConstants.CellConstants.CellDistance;
        }
        else
        {
            translateX = currentMonthOffset - SvgConstants.CellConstants.CellSize;
        }

        var widthOfGroup = GetGroupWidth(GetCalendarWeeksInMonth(firstDayOfNextMonth.Year, firstDayOfNextMonth.Month));
        var result = $@"<g transform=""translate({translateX}, {SvgConstants.MonthGroupsConstants.MonthGroupYTranslate})"">
                            <!-- Подпись месяца -->
                            <text class=""label"" x=""{widthOfGroup / 2}"" y=""{SvgConstants.LabelsConstants.MonthLabelsYTranslate}"" text-anchor=""middle"" dominant-baseline=""central"">
                                {GetMonthLabel(firstDayOfNextMonth.Month, firstDayOfNextMonth.Year)}
                            </text>
                            {dayCellsSvg}
                        </g>";

        var offset = translateX + widthOfGroup;
        return (result, offset);
    }


    private static string GetMonthName(int month) => month switch
    {
        1 => "Янв",
        2 => "Фев",
        3 => "Мар",
        4 => "Апр",
        5 => "Май",
        6 => "Июн",
        7 => "Июл",
        8 => "Авг",
        9 => "Сен",
        10 => "Окт",
        11 => "Ноя",
        12 => "Дек",
        _ => throw new ArgumentOutOfRangeException(),
    };

    private static string GetMonthLabel(int month, int year) => $"{GetMonthName(month)}'{year % 100}";

    private static int GetYOffsetByDayOfWeek(DayOfWeek dayOfWeek) => dayOfWeek switch
    {
        DayOfWeek.Monday => 0,
        DayOfWeek.Tuesday => SvgConstants.CellConstants.CellOffset,
        DayOfWeek.Wednesday => SvgConstants.CellConstants.CellOffset * 2,
        DayOfWeek.Thursday => SvgConstants.CellConstants.CellOffset * 3,
        DayOfWeek.Friday => SvgConstants.CellConstants.CellOffset * 4,
        DayOfWeek.Saturday => SvgConstants.CellConstants.CellOffset * 5,
        DayOfWeek.Sunday => SvgConstants.CellConstants.CellOffset * 6,
        _ => throw new ArgumentOutOfRangeException(),
    };

    private static int GetGroupWidth(int weeksCount) => weeksCount switch
    {
        4 => SvgConstants.CellConstants.CellOffset * 4 - SvgConstants.CellConstants.CellDistance,
        5 => SvgConstants.CellConstants.CellOffset * 5 - SvgConstants.CellConstants.CellDistance,
        6 => SvgConstants.CellConstants.CellOffset * 6 - SvgConstants.CellConstants.CellDistance,
        _ => throw new ArgumentOutOfRangeException(),
    };

    private static string GetCellColor(short dayValue) => dayValue switch
    {
        -1 => SvgConstants.CellConstants.RedCellColor,
        0 => SvgConstants.CellConstants.DefaultCellColor,
        1 => SvgConstants.CellConstants.GreenCellColor,
        _ => throw new ArgumentOutOfRangeException(),
    };

    private static int GetCalendarWeeksInMonth(int year, int month, DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
    {
        var firstDay = new DateTime(year, month, 1);
        int daysInMonth = DateTime.DaysInMonth(year, month); // [0.6.2]
        var lastDay = new DateTime(year, month, daysInMonth);

        int offsetStart = ((int)firstDay.DayOfWeek - (int)firstDayOfWeek + 7) % 7;
        var startOfFirstWeek = firstDay.AddDays(-offsetStart).Date;

        int offsetEnd = ((int)lastDay.DayOfWeek - (int)firstDayOfWeek + 7) % 7;
        var startOfLastWeek = lastDay.AddDays(-offsetEnd).Date;

        return (startOfLastWeek - startOfFirstWeek).Days / 7 + 1;
    }
    
    private string ShortenTrackName(string trackName)
    {
        if (trackName.Length <= 40)
        {
            return trackName;
        }

        return trackName[..38].Trim() + "...";
    }
}
