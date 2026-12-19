using Dapper;
using Npgsql;
using ProgressTrackerBot.Host.Entities.Tracks;
using ProgressTrackerBot.Host.Features.Tracks.AddTrack.Data.Models;

namespace ProgressTrackerBot.Host.Features.Tracks.AddTrack.Data;

internal class AddTrackRepository(NpgsqlDataSource dataSource) : IAddTrackRepository
{
    public async Task<Track> AddTrack(AddTrackNameModel model)
    {
        const string sql = $@"
                           INSERT INTO public.tracks (
                               user_id,
                               name             
                           )
                           VALUES (
                               @{nameof(AddTrackNameModel.UserId)},
                               @{nameof(AddTrackNameModel.Name)}
                           )
                           RETURNING 
                           id AS {nameof(Track.Id)}, 
                           user_id AS {nameof(Track.UserId)}, 
                           name AS {nameof(Track.Name)},
                           weekdays_mask AS {nameof(Track.WeekdaysMask)},
                           sound_on AS {nameof(Track.SoundOn)},
                           reminder_hour AS {nameof(Track.ReminderHour)};
                           ";

        await using var connection = await dataSource.OpenConnectionAsync();

        return await connection.QuerySingleAsync<Track>(sql, model);
    }
}
