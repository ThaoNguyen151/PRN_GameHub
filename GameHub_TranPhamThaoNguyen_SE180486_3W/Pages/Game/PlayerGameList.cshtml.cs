using DAL.Models;
using DAL.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GameHub_TranPhamThaoNguyen_SE180486_3W.Pages.Game
{
    public class PlayerGameListModel : PageModel
    {
        private readonly IGameRepository _gameRepository;

        public PlayerGameListModel(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public IList<PlayerGame> PlayerGames { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = HttpContext.User;
            if (user.Identity.IsAuthenticated)
            {
                var playerId = int.Parse(user.Claims.FirstOrDefault(c => c.Type == "PlayerId").Value);
                PlayerGames = await _gameRepository.GetAllPlayerGamesAsync();
                return Page();
            }
            return RedirectToPage("/Account/Login");
        }
    }
}