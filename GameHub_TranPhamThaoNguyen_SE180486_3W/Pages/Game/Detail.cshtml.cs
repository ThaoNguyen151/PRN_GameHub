using BLL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GameHub_TranPhamThaoNguyen_SE180486_3W.Pages.Game
{
    public class DetailModel : PageModel
    {
        private readonly IGameService _gameService;

        public DetailModel(IGameService gameService)
            => _gameService = gameService;

        public DAL.Models.Game? Game { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToPage("/Login");

            if (!TempData.ContainsKey("SelectedGameId"))
            {
                return RedirectToPage("./Index");
            }

            int id = (int)TempData["SelectedGameId"];

            try
            {
                Game = await _gameService.GetByIdAsync(id);
                if (Game == null)
                    return RedirectToPage("./Index");
            }
            catch (System.Exception)
            {
                return RedirectToPage("./Index");
            }

            return Page();
        }
    }
}
