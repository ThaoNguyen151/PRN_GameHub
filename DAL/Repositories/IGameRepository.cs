using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public interface IGameRepository
    {
        Task<List<Developer>> GetAllDevAsync();
        Task<List<GameCategory>> GetAllCateAsync();
        Task<Game?> GetByIdAsync(int id);
        Task<List<Game>> GetGamesAsync(int page, int pageSize);
        Task<int> CountGamesAsync();
        Task<int> CreateGameAsync(Game entity);
        Task DeleteGameAsync(int id);
        Task UpdateGameAsync(int id, Game entity);
        Task<Game> GetGameByIdAsync(int id);
        Task AddPlayerToGameAsync(int playerId, int gameId, DateTime purchaseDate);
        Task<bool> IsPlayerRegisteredAsync(int playerId, int gameId);
        Task<Player?> GetPlayerByUserIdAsync(int userId);
        Task<List<PlayerGame>> GetAllPlayerGamesAsync();
    }
}
