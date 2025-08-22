using BLL.Dtos;
using DAL.Models;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _repository;
        private const int DEFAULT_PAGE_SIZE = 10;

        public GameService(IGameRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CountGamesAsync()
        {
            return await _repository.CountGamesAsync();
        }

        public async Task<Game?> GetByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task<List<Game>> GetGamesAsync(int page, int pageSize)
            => await _repository.GetGamesAsync(page, pageSize);

        public async Task<List<Game>> GetGamesAsync(int page)
            => await _repository.GetGamesAsync(page, DEFAULT_PAGE_SIZE);

        public async Task<List<Developer>> GetAllDevAsync()
            => await _repository.GetAllDevAsync();

        public async Task<List<GameCategory>> GetAllCateAsync()
            => await _repository.GetAllCateAsync();

        public async Task<int> CreateGameAsync(GameDto dto)
        {
            var entity = new Game
            {
                DeveloperId = dto.DeveloperId,
                CategoryId = dto.CategoryId,
                Title = dto.Title?.Trim() ?? string.Empty,
                Description = dto.Description?.Trim(),
                Price = dto.Price,
                ReleaseDate = dto.ReleaseDate,
                AgeRating = dto.AgeRating?.Trim(),
                GameSize = dto.GameSize,
                Version = dto.Version?.Trim(),
                IsActive = dto.IsActive,
                CountPlayer = 0 // Initialize to 0
            };

            return await _repository.CreateGameAsync(entity);
        }

        public async Task DeleteGameAsync(int id)
        {
            await _repository.DeleteGameAsync(id);
        }

        public async Task UpdateGameAsync(int id, GameDto dto)
        {
            var entity = new Game
            {
                GameId = id,
                DeveloperId = dto.DeveloperId,
                CategoryId = dto.CategoryId,
                Title = dto.Title?.Trim() ?? string.Empty,
                Description = dto.Description?.Trim(),
                Price = dto.Price,
                ReleaseDate = dto.ReleaseDate,
                AgeRating = dto.AgeRating?.Trim(),
                GameSize = dto.GameSize,
                Version = dto.Version?.Trim(),
                IsActive = dto.IsActive
            };
            await _repository.UpdateGameAsync(id, entity);
        }

        public async Task<List<Game>> GetGamesWithPlayerCountAsync(int page, int pageSize)
        {
            var games = await _repository.GetGamesAsync(page, pageSize);
            foreach (var game in games)
            {
                game.CountPlayer = game.PlayerGames?.Count ?? 0;
            }
            return games;
        }

        public async Task RegisterPlayerForGameAsync(int userId, int gameId)
        {
            var player = await _repository.GetPlayerByUserIdAsync(userId);
            if (player == null)
            {
                throw new Exception("Không tìm thấy thông tin người chơi.");
            }

            Console.WriteLine($"[DEBUG] PlayerId={player.PlayerId}, GameId={gameId}");

            var isRegistered = await _repository.IsPlayerRegisteredAsync(player.PlayerId, gameId);
            if (isRegistered)
            {
                throw new Exception("Bạn đã đăng ký game này rồi.");
            }

            await _repository.AddPlayerToGameAsync(player.PlayerId, gameId, DateTime.Now);

            // Update player count
            var gameToUpdate = await _repository.GetGameByIdAsync(gameId);
            if (gameToUpdate != null)
            {
                gameToUpdate.CountPlayer = (gameToUpdate.CountPlayer ?? 0) + 1;
                await _repository.UpdateGameAsync(gameToUpdate.GameId, gameToUpdate);
            }
        }

        public async Task<bool> IsPlayerRegisteredAsync(int userId, int gameId)
        {
            var player = await _repository.GetPlayerByUserIdAsync(userId);
            if (player == null) return false;
            return await _repository.IsPlayerRegisteredAsync(player.PlayerId, gameId);
        }

        public async Task<int?> GetPlayerIdByUserIdAsync(int userId)
        {
            var player = await _repository.GetPlayerByUserIdAsync(userId);
            return player?.PlayerId;
        }

        public async Task<List<PlayerGame>> GetAllPlayerGamesAsync()
        {
            return await _repository.GetAllPlayerGamesAsync();
        }
    }
}
