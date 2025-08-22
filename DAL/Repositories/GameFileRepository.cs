using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class GameFileRepository : IGameFileRepository
    {
        private readonly GameDbContext _context;
        public GameFileRepository(GameDbContext context) => _context = context;

        public async Task<GameFile> AddFileAsync(GameFile file)
        {
            _context.GameFiles.Add(file);
            await _context.SaveChangesAsync();
            return file;
        }
    }
}
