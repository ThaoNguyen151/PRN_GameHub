using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly GameDbContext _context;

        public GameRepository(GameDbContext context)
        {
            _context = context;
        }

        public async Task<List<Game>> GetGamesAsync(int page, int pageSize)
        {
            return await _context.Games
                                 .Include(g => g.Developer)
                                 .Include(g => g.Category)
                                 .Include(g => g.PlayerGames)
                                 .Where(g => g.IsActive == true) // Only show active games
                                 .OrderBy(g => g.GameId)
                                 .Skip((page - 1) * pageSize)
                                 .Take(pageSize)
                                 .ToListAsync();
        }

        public async Task<Game?> GetByIdAsync(int id)
        {
            return await _context.Games
                .Include(p => p.Category)
                .Include(p => p.Developer)
                .Include(p => p.PlayerGames)
                .FirstOrDefaultAsync(g => g.GameId == id);
        }

        public async Task<Game> GetGameByIdAsync(int id)
        {
            return await _context.Games
                .Include(g => g.PlayerGames)
                .FirstOrDefaultAsync(g => g.GameId == id);
        }

        public async Task AddPlayerToGameAsync(int playerId, int gameId, DateTime purchaseDate)
        {
            var playerGame = new PlayerGame
            {
                PlayerId = playerId,
                GameId = gameId,
                PurchaseDate = purchaseDate
            };


            _context.PlayerGames.Add(playerGame);
            await _context.SaveChangesAsync();
            Console.WriteLine($"[DEBUG] Đã lưu PlayerGame: PlayerId={playerId}, GameId={gameId}");
        }

        public async Task<int> CountGamesAsync()
        {
            return await _context.Games
                .Where(g => g.IsActive == true)
                .CountAsync();
        }

        public async Task<List<Developer>> GetAllDevAsync()
        {
            return await _context.Developers
                .OrderBy(t => t.DeveloperName)
                .ToListAsync();
        }

        public async Task<List<GameCategory>> GetAllCateAsync()
        {
            return await _context.GameCategories
                .OrderBy(t => t.CategoryName)
                .ToListAsync();
        }

        public async Task<int> CreateGameAsync(Game entity)
        {
            _context.Games.Add(entity);
            await _context.SaveChangesAsync();
            return entity.GameId;
        }

        public async Task DeleteGameAsync(int id)
        {
            var entity = await _context.Games.FindAsync(id);
            if (entity == null) return;

            // Soft delete - set IsActive to false instead of removing
            entity.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task UpdateGameAsync(int id, Game updated)
        {
            var entity = await _context.Games.FindAsync(id);
            if (entity == null) return;

            entity.DeveloperId = updated.DeveloperId;
            entity.CategoryId = updated.CategoryId;
            entity.Title = updated.Title.Trim();
            entity.Description = updated.Description?.Trim();
            entity.Price = updated.Price;
            entity.AgeRating = updated.AgeRating?.Trim();
            entity.GameSize = updated.GameSize;
            entity.Version = updated.Version?.Trim();
            entity.IsActive = updated.IsActive;

            if (updated.ReleaseDate.HasValue && updated.ReleaseDate.Value != default)
            {
                entity.ReleaseDate = updated.ReleaseDate.Value;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsPlayerRegisteredAsync(int playerId, int gameId)
        {
            return await _context.PlayerGames.AnyAsync(pg => pg.PlayerId == playerId && pg.GameId == gameId);
        }

        public async Task<Player?> GetPlayerByUserIdAsync(int userId)
        {
            return await _context.Players.FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<List<PlayerGame>> GetAllPlayerGamesAsync()
        {
            return await _context.PlayerGames
                                 .Include(pg => pg.Player)
                                 .Include(pg => pg.Game)
                                 .ToListAsync();
        }
    }
}
