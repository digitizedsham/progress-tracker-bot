using ProgressTrackerBot.Host.Common.SvgGenerators;
using ProgressTrackerBot.Host.Common.SvgToPngConverter;
using ProgressTrackerBot.Host.Entities.Tracks;
using ProgressTrackerBot.Host.Telegram;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ProgressTrackerBot.Host.Features.GetRandomImage.Handlers;

internal class GetRandomImageCommandHandler(
    ITelegramBotClient bot,
    IThreeMonthsSvgGenerator svgGenerator,
    ISvgToPngConverter svgToPngConverter) : IMessageCommandHandler
{
    public string CommandName { get; } = "/getrnd";

    public async Task Handle(Message message, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(new DateTime(2026, 2, 20));
        var svg = svgGenerator.Generate(
            "Обычное название", 
            today, 
            new TrackMonth {Year = 2026, Month = 1}, 
            new TrackMonth {Year = 2026, Month = 2}, 
            new TrackMonth {Year = 2026, Month = 3});
        
        var png = svgToPngConverter.Convert(svg);
        
        using var stream = new MemoryStream(png);

        await bot.SendPhoto(
            chatId: message.Chat.Id,
            photo: InputFile.FromStream(stream),
            caption: "Обычное название",
            parseMode: ParseMode.Html,
            disableNotification: true,
            cancellationToken: cancellationToken);
    }
}