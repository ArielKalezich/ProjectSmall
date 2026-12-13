using ProjectSmall.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectSmall.Services
{
   public interface IDatabaseService
    {
        Task InitializeAsync();

        Task<User?> GetUserByUsernameAsync(string username);
        Task<List<User>> GetAllUsersAsync();
        Task<int> AddUserAsync(User user);
        Task<int> UpdateUserAsync(User user);
        Task<int> DeleteUserAsync(User user);

        Task<int> AddGameResultAsync(GameResult result);

    }
}
