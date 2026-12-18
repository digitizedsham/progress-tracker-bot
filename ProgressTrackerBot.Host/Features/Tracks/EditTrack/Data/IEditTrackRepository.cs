using ProgressTrackerBot.Host.Entities.Tracks;
using ProgressTrackerBot.Host.Features.Tracks.EditTrack.Data.Models;

namespace ProgressTrackerBot.Host.Features.Tracks.EditTrack.Data;

internal interface IEditTrackRepository
{
    public Task<Track?> EditTrackSettings(EditTrackSettingsModel model);
    
    public Task<Track?> GetTrack(long trackId);
}