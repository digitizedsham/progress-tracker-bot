using Dapper;
using Npgsql;
using ProgressTrackerBot.Host.Entities.Tracks;
using ProgressTrackerBot.Host.Features.Notifications.Data.Models;

namespace ProgressTrackerBot.Host.Features.Notifications.Data;

internal class NotificationsSenderRepository(NpgsqlDataSource dataSource) : INotificationsSenderRepository
{
    public async Task<IEnumerable<NotificationToSendModel>> GetNotificationsToSend(short limit = 100)
    {
        const string sql = $@"
                           WITH batch AS
                           (
                               SELECT id
                               FROM public.notifications
                               WHERE
                                   (
                                       status = 'pending'
                                       AND next_attempt_at <= NOW()
                                   )
                                   OR
                                   (
                                       status = 'processing'
                                       AND locked_until <= NOW()
                                   )
                               ORDER BY id
                               LIMIT @Limit
                               FOR UPDATE SKIP LOCKED
                           )
                           UPDATE public.notifications n
                           SET
                               status = 'processing',
                               locked_until = NOW() + INTERVAL '2 minutes',
                               attempts = attempts + 1
                           FROM batch
                           WHERE n.id = batch.id
                           RETURNING
                               n.id AS {nameof(NotificationToSendModel.Id)},
                               n.track_id AS {nameof(NotificationToSendModel.TrackId)},
                               n.user_id AS {nameof(NotificationToSendModel.UserId)},
                               n.scheduled_at AS {nameof(NotificationToSendModel.ScheduledAt)},
                               n.attempts AS {nameof(NotificationToSendModel.Attempts)};
                           ";

        await using var connection = await dataSource.OpenConnectionAsync();

        return await connection.QueryAsync<NotificationToSendModel>(
            sql,
            new
            {
                Limit = limit
            });
    }

    public async Task<TrackInfoModel> GetTrackInfo(long trackId, DateOnly date)
    {
        const string sql = """
        SELECT
            t.id AS TrackId,
            t.user_id AS UserId,
            t.name AS Name,
            t.sound_on AS SoundOn,

            tm.year AS Year,
            tm.month AS Month,
            tm.days AS Days

        FROM public.tracks t

        LEFT JOIN public.track_months tm
            ON tm.track_id = t.id
            AND (
                (tm.year = @PreviousYear AND tm.month = @PreviousMonth)
                OR
                (tm.year = @CurrentYear AND tm.month = @CurrentMonth)
                OR
                (tm.year = @NextYear AND tm.month = @NextMonth)
            )

        WHERE t.id = @TrackId;
        """;

        var previousMonth = date.AddMonths(-1);
        var nextMonth = date.AddMonths(1);

        var parameters = new
        {
            TrackId = trackId,

            PreviousYear = (short)previousMonth.Year,
            PreviousMonth = (short)previousMonth.Month,

            CurrentYear = (short)date.Year,
            CurrentMonth = (short)date.Month,

            NextYear = (short)nextMonth.Year,
            NextMonth = (short)nextMonth.Month
        };

        await using var connection = await dataSource.OpenConnectionAsync();

        var trackMonths = new List<TrackMonth>();

        var tracks = await connection.QueryAsync<
            TrackInfoModel,
            TrackMonth,
            TrackInfoModel>(
            sql,
            (track, month) =>
            {
                if (month is not null)
                {
                    trackMonths.Add(month);
                }

                return track;
            },
            parameters,
            splitOn: "Year");

        var result = tracks.FirstOrDefault();

        if (result is null)
        {
            throw new KeyNotFoundException($"Цель с идентификатором {trackId} не найдена.");
        }

        result.TrackMonths =
        [
            GetOrCreateMonth(trackMonths, trackId, previousMonth),
            GetOrCreateMonth(trackMonths, trackId, date),
            GetOrCreateMonth(trackMonths, trackId, nextMonth)
        ];

        return result;
    }

    public async Task MarkNotificationAsSent(long notificationId)
    {
        const string sql = """
                           UPDATE public.notifications
                           SET
                               status = 'sent',
                               sent_at = NOW(),
                               locked_until = NULL
                           WHERE id = @NotificationId;
                           """;

        await using var connection = await dataSource.OpenConnectionAsync();

        await connection.ExecuteAsync(sql, new
        {
            NotificationId = notificationId
        });
    }

    public async Task MarkNotificationAsFailed(long notificationId, string errorMessage)
    {
        const string sql = """
                           UPDATE public.notifications
                           SET
                               status = 'failed',
                               last_error = @ErrorMessage
                           WHERE id = @NotificationId;
                           """;

        await using var connection = await dataSource.OpenConnectionAsync();

        await connection.ExecuteAsync(sql, new
        {
            NotificationId = notificationId,
            ErrorMessage = errorMessage
        });
    }

    private static TrackMonth GetOrCreateMonth(
    List<TrackMonth> months,
    long trackId,
    DateOnly date)
    {
        return months.FirstOrDefault(x => x.Year == date.Year && x.Month == date.Month)
            ?? new TrackMonth
            {
                TrackId = trackId,
                Year = (short)date.Year,
                Month = (short)date.Month
            };
    }
}
