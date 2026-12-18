using ProgressTrackerBot.Host.Entities.Tracks;
using ProgressTrackerBot.Host.Features.Tracks.AddTrack.Data.Models;

namespace ProgressTrackerBot.Host.Features.Tracks.AddTrack.Data;

internal interface IAddTrackRepository
{
    public Task<Track> AddTrack(AddTrackNameModel model);
}