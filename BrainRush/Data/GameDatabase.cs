using BrainRush.Models;
using SQLite;

namespace BrainRush.Data;

public sealed class GameDatabase
{
    private SQLiteAsyncConnection? _database;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database is not null) return _database;
        await _lock.WaitAsync();
        try
        {
            if (_database is null)
            {
                var path = Path.Combine(FileSystem.AppDataDirectory, "brainrush.db3");
                _database = new SQLiteAsyncConnection(path);
                await _database.CreateTableAsync<GameScore>();
            }
            return _database;
        }
        finally { _lock.Release(); }
    }

    public async Task SaveScoreAsync(GameScore score) =>
        await (await GetDatabaseAsync()).InsertAsync(score);

    public async Task<List<GameScore>> GetRecentScoresAsync(int limit = 8) =>
        await (await GetDatabaseAsync()).Table<GameScore>()
            .OrderByDescending(x => x.PlayedAt).Take(limit).ToListAsync();

    public async Task<int> GetBestScoreAsync()
    {
        var scores = await (await GetDatabaseAsync()).Table<GameScore>()
            .OrderByDescending(x => x.Points).ToListAsync();
        return scores.FirstOrDefault()?.Points ?? 0;
    }

    public async Task<int> GetGamesPlayedAsync() =>
        await (await GetDatabaseAsync()).Table<GameScore>().CountAsync();
}