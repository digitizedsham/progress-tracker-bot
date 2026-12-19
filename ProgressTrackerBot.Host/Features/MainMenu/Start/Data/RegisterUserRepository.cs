using Dapper;
using Npgsql;
using ProgressTrackerBot.Host.Features.MainMenu.Start.Data.Models;

namespace ProgressTrackerBot.Host.Features.MainMenu.Start.Data;

internal sealed class RegisterUserRepository(NpgsqlDataSource dataSource) : IRegisterUserRepository
{
    public async Task AddOrUpdate(AddUserModel model)
    {
        const string sql = $@"
                           INSERT INTO public.users (
                               id,
                               username
                           )
                           VALUES (
                               @{nameof(AddUserModel.Id)},
                               @{nameof(AddUserModel.Username)}
                           )
                           ON CONFLICT (id)
                           DO UPDATE SET
                               username = EXCLUDED.username
                           ";

        await using var connection = await dataSource.OpenConnectionAsync();

        await connection.ExecuteAsync(sql, model);
    }
}
