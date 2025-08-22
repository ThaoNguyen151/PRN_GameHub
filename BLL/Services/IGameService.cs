using BLL.Dtos;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IGameService
    {
        Task<List<Developer>> GetAllDevAsync();
        Task<List<GameCategory>> GetAllCateAsync();
        Task<Game?> GetByIdAsync(int id);
        Task<List<Game>> GetGamesAsync(int page);
        Task<List<Game>> GetGamesAsync(int page, int pageSize);
        Task<int> CountGamesAsync();
        Task<int> CreateGameAsync(GameDto dto);
        Task DeleteGameAsync(int id);
        Task UpdateGameAsync(int id, GameDto dto);
        Task RegisterPlayerForGameAsync(int userId, int gameId);
        Task<List<Game>> GetGamesWithPlayerCountAsync(int page, int pageSize);
        Task<bool> IsPlayerRegisteredAsync(int userId, int gameId);
        Task<int?> GetPlayerIdByUserIdAsync(int userId);
        Task<List<PlayerGame>> GetAllPlayerGamesAsync();

    }

}
