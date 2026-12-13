using ProjectSmall.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectSmall.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly SQLiteAsyncConnection _db;
        private Task? _initTask;

        public DatabaseService(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
        }

        public Task InitializeAsync()
        {
            _initTask ??= InitializeInternalAsync();
            return _initTask;
        }

        private async Task InitializeInternalAsync()
        {
            await _db.CreateTableAsync<User>();
            await _db.CreateTableAsync<GameResult>();
        }

        // --- פעולות על משתמשים ---
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            await InitializeAsync();
            return await _db.Table<User>()
                .Where(u => u.Username == username)
                .FirstOrDefaultAsync();
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            await InitializeAsync();
            return await _db.Table<User>()
                .OrderByDescending(u => u.Rating)
                .ToListAsync();
        }

        public async Task<int> AddUserAsync(User user)
        {
            await InitializeAsync();
            return await _db.InsertAsync(user);
        }

        public async Task<int> UpdateUserAsync(User user)
        {
            await InitializeAsync();
            return await _db.UpdateAsync(user);
        }

        public async Task<int> DeleteUserAsync(User user)
        {
            await InitializeAsync();
            return await _db.DeleteAsync(user);
        }

        // --- פעולות על היסטוריית משחקים ואגריגציה ---
        public async Task<int> AddGameResultAsync(GameResult result)
        {
            await InitializeAsync();
            return await _db.InsertAsync(result);
        }
    }
}