using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using ProgressTrackerBot.Host.Common.SvgGenerators;
using ProgressTrackerBot.Host.Common.SvgToPngConverter;
using ProgressTrackerBot.Host.Entities.Tracks;
using Xunit.Abstractions;

namespace ProgressTrackerBot.Tests.SvgGenerator;

public class ThreeMonthsSvgGeneratorTests(ITestOutputHelper testOutputHelper)
{
    [Theory(Skip = "Для экспериментов с генерацией svg.")]
    [InlineData("Обычное название", 2024, 5)]
    public void GenerateExampleOfThreeMonthsSvg(string trackName, int year, int month)
    {
        var threeMonthsSvgGenerator = new ThreeMonthsSvgGenerator();
        var processingDayDate = DateOnly.FromDateTime(new DateTime(year, month, 15));
        var monthAgo = processingDayDate.AddMonths(-1);
        var monthForward = processingDayDate.AddMonths(1);
        
        var previousMonth = new TrackMonth
        {
            Month = (short)monthAgo.Month,
            Year = (short)monthAgo.Year,
            Days = GetRandomArrayOfDays(monthAgo)
        };

        var currentMonth = new TrackMonth
        {
            Month = (short)processingDayDate.Month,
            Year = (short)processingDayDate.Year,
            Days = GetRandomArrayOfDays(processingDayDate),
        };

        var nextMonth = new TrackMonth
        {
            Month = (short)monthForward.Month,
            Year = (short)monthForward.Year,
        };
    
        var result = threeMonthsSvgGenerator.Generate(trackName, processingDayDate, previousMonth, currentMonth, nextMonth);

        testOutputHelper.WriteLine(result);
    }
    
    [Fact(Skip = "Для экспериментов с генерацией множества png изображений.")]
    public void GenerateManyImages()
    {
        var threeMonthsGenerator = new ThreeMonthsSvgGenerator();
        var stopwatch = Stopwatch.StartNew();
        for (int year = 2020; year <= 2028; year++)
        {
            for (int month = 1; month <= 12; month++)
            {
                var processingDayDate = DateOnly.FromDateTime(new DateTime(year, month, DateTime.DaysInMonth(year, month)));
                var monthAgo = processingDayDate.AddMonths(-1);
                var monthForward = processingDayDate.AddMonths(1);
                
                var previousMonth = new TrackMonth
                {
                    Month = (short)monthAgo.Month,
                    Year = (short)monthAgo.Year,
                    Days = GetRandomArrayOfDays(monthAgo)
                };

                var currentMonth = new TrackMonth
                {
                    Month = (short)processingDayDate.Month,
                    Year = (short)processingDayDate.Year,
                    Days = GetRandomArrayOfDays(processingDayDate),
                };

                var nextMonth = new TrackMonth
                {
                    Month = (short)monthForward.Month,
                    Year = (short)monthForward.Year,
                };
                
                var result = threeMonthsGenerator.Generate(GenerateTrackName(), processingDayDate, previousMonth, currentMonth, nextMonth);

                var svgToPngConverter = new SvgToPngConverter();
                var png = svgToPngConverter.Convert(result);

                File.WriteAllBytes($"images/output{processingDayDate.ToString("yyyy.MM")}.png", png);
            }
        }
        stopwatch.Stop();
        testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());
    }

    private static short[] GetRandomArrayOfDays(DateOnly monthAgo)
    {
        var random = new Random();
        var days = new short[DateTime.DaysInMonth(monthAgo.Year, monthAgo.Month)];

        for (var i = 0; i < days.Length; i++)
        {
            var rnd = random.Next(0, 10);

            days[i] = rnd switch
            {
                < 5 => 0,
                < 8 => 1,
                _ => -1
            };
        }
        return days;
    }
    
    private static string GenerateTrackName()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz" +
                             "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
                             "0123456789";
        
        var random = new Random();
        var wordsCount = random.Next(1, 15);
        
        StringBuilder trackNameBuilder = new StringBuilder();

        for (int i = 0; i < wordsCount; i++)
        {
            var charsInWord = random.Next(1, 15);
            trackNameBuilder.Append(RandomNumberGenerator.GetString(chars, charsInWord));
            trackNameBuilder.Append(' ');
        }

        return trackNameBuilder.ToString().TrimEnd();
    }
}