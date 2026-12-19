using System.Diagnostics;
using ProgressTrackerBot.Host.Common;
using ProgressTrackerBot.Host.Common.SvgGenerators;
using ProgressTrackerBot.Host.Common.SvgToPngConverter;
using ProgressTrackerBot.Host.Features.Notifications.Data;
using ProgressTrackerBot.Host.Features.Notifications.Data.Models;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace ProgressTrackerBot.Host.Features.Notifications.BackgroundWorkers;

internal class NotificationsSender(
    ITelegramBotClient bot,
    INotificationsSenderRepository notificationsSenderRepository,
    IThreeMonthsSvgGenerator svgGenerator,
    ISvgToPngConverter svgToPngConverter,
    ILogger<NotificationsSender> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();

                // TODO: переделать все более вдумчиво, если появится хоть какая-то нагрузка (более 100 уведомлений в час).
                var sentNotificationsCount = await SendNotifications(stoppingToken);

                stopwatch.Stop();

                logger.LogInformation(
                    "Рассылка {SentNotificationsCount} уведомлений заняла {ElapsedMilliseconds} миллисекунд.",
                    sentNotificationsCount,
                    stopwatch.ElapsedMilliseconds);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "При рассылке уведомлений произошло исключение.");
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private async Task<int> SendNotifications(CancellationToken cancellationToken)
    {
        var notificationsToSend = (await notificationsSenderRepository.GetNotificationsToSend()).ToArray();

        foreach (var notification in notificationsToSend)
        {
            await SendNotification(notification, cancellationToken);
            await Task.Delay(1000, cancellationToken);
        }

        return notificationsToSend.Length;
    }

    private async Task SendNotification(NotificationToSendModel notification, CancellationToken cancellationToken)
    {
        try
        {
            var moscowDateTime = notification.ScheduledAt.AddHours(3);
            var currentDate = DateOnly.FromDateTime(moscowDateTime.DateTime);
            var trackInfo = await notificationsSenderRepository.GetTrackInfo(notification.TrackId, currentDate);

            var svg = svgGenerator.Generate(
                trackInfo.Name,
                currentDate,
                trackInfo.TrackMonths[0],
                trackInfo.TrackMonths[1],
                trackInfo.TrackMonths[2]);

            var png = svgToPngConverter.Convert(svg);
            using var stream = new MemoryStream(png);

            await bot.SendPhoto(
            chatId: trackInfo.UserId,
            photo: InputFile.FromStream(stream),
            caption: GetMessageText(trackInfo, currentDate),
            parseMode: ParseMode.Html,
            replyMarkup: GetMenuKeyboard(),
            disableNotification: !trackInfo.SoundOn,
            cancellationToken: cancellationToken);

            await notificationsSenderRepository.MarkNotificationAsSent(notification.Id);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Не удалось отправить уведомление Id:{NotificationId} по цели TrackId:{TrackId} для пользователя UserId:{UserId}.",
                notification.Id,
                notification.TrackId,
                notification.UserId);

            if (notification.Attempts > 2)
            {
                await notificationsSenderRepository.MarkNotificationAsFailed(notification.Id, ex.Message);
            }
        }
    }

    private static string GetMessageText(TrackInfoModel trackInfo, DateOnly date)
    {
        return $"Вы выполнили свою цель \"{trackInfo.Name}\" {date:yyyy.MM.dd}?";
    }

    private static InlineKeyboardMarkup GetMenuKeyboard()
    {
        return new InlineKeyboardMarkup([
            [
                InlineKeyboardButton.WithCallbackData(
                    text: "Да 👍",
                    callbackData: $"{CommandNameConstants.SetTrackResultCommandName} {true}"),
                InlineKeyboardButton.WithCallbackData(
                    text: "Нет 👎",
                    callbackData: $"{CommandNameConstants.SetTrackResultCommandName} {false}")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    text: $"{CommandTitleConstants.MenuCommandTitle}",
                    callbackData: CommandNameConstants.NewMessageMenuCommandName)
            ]
        ]);
    }
}
