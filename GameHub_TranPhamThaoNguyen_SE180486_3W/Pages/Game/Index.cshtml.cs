using BLL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GameHub_TranPhamThaoNguyen_SE180486_3W.Pages.Game
{
    public class IndexModel : PageModel
    {
        private readonly IGameService _gameService;
        private const int PageSize = 3;

        public IndexModel(IGameService gameService)
            => _gameService = gameService;

        [BindProperty(SupportsGet = true)]
        public int Pages { get; set; } = 1;

        public List<DAL.Models.Game> Games { get; set; } = new List<DAL.Models.Game>();
        public int TotalPages { get; set; }
        public bool IsDeveloper => HttpContext.Session.GetString("Role") == "Developer";
        public bool IsPlayer => HttpContext.Session.GetString("Role") == "Player";
        public Dictionary<int, bool> IsRegistered { get; set; } = new Dictionary<int, bool>();

        public IActionResult OnPostViewDetail(int gameId)
        {
            TempData["SelectedGameId"] = gameId;
            return RedirectToPage("/Game/Detail");
        }

        public IActionResult OnPostEditRedirect(int gameId)
        {
            TempData["SelectedGameId"] = gameId;
            return RedirectToPage("/Game/Edit");
        }

        public IActionResult OnPostDeleteRedirect(int gameId)
        {
            TempData["SelectedGameId"] = gameId;
            return RedirectToPage("/Game/Delete");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToPage("/Login");
            await LoadGamesAndPlayerStatus();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToPage("/Login");
            await LoadGamesAndPlayerStatus();
            return Page();
        }

        public async Task<IActionResult> OnPostRegister(int gameId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToPage("/Login");
            }
            try
            {
                await _gameService.RegisterPlayerForGameAsync(userId.Value, gameId);
                TempData["SuccessMessage"] = "Đăng ký game thành công!";
            }
            catch (Exception ex)
            {
                //TempData["ErrorMessage"] = ex.Message;
            }
            return await OnGetAsync();
        }

        private async Task LoadGamesAndPlayerStatus()
        {
            try
            {
                var totalCount = await _gameService.CountGamesAsync();
                TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
                if (Pages > TotalPages && TotalPages > 0)
                {
                    Pages = TotalPages;
                }
                Games = await _gameService.GetGamesWithPlayerCountAsync(Pages, PageSize);
                if (IsPlayer)
                {
                    var userId = HttpContext.Session.GetInt32("UserId");
                    if (userId.HasValue)
                    {
                        foreach (var game in Games)
                        {
                            IsRegistered[game.GameId] = await _gameService.IsPlayerRegisteredAsync(userId.Value, game.GameId);
                        }
                    }
                }
            }
            catch (Exception)
            {
                Games = new List<DAL.Models.Game>();
                TotalPages = 0;
            }
        }
    }
}
