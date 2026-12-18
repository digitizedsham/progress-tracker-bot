using ProgressTrackerBot.Host.Features.MainMenu.Start.Data.Models;

namespace ProgressTrackerBot.Host.Features.MainMenu.Start.Data;

internal interface IRegisterUserRepository
{
    public Task AddOrUpdate(AddUserModel model);
}