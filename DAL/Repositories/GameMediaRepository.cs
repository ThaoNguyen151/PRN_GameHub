using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class GameMediaRepository : IGameMediaRepository
    {
        private readonly GameDbContext _context;
        public GameMediaRepository(GameDbContext context) => _context = context;

        public async Task<GameMedium> AddMediaAsync(GameMedium media)
        {
            _context.GameMedia.Add(media);
            await _context.SaveChangesAsync();
            return media;
        }
    }
}
