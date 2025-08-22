using BLL.Services;
using GameHub_TranPhamThaoNguyen_SE180486_3W.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;

namespace GameHub_TranPhamThaoNguyen_SE180486_3W.Pages.Game
{
    public class DeleteModel : PageModel
    {
        private readonly IGameService _game;
        private readonly IHubContext<GameHub> _hubContext;

        public DeleteModel(IGameService game, IHubContext<GameHub> hubContext)
        {
            _game = game;
            _hubContext = hubContext;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public DAL.Models.Game? Game { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToPage("/Login");

            if (HttpContext.Session.GetString("Role") != "Developer")
                return RedirectToPage("/Game/Index");

            if (!TempData.ContainsKey("SelectedGameId"))
                return RedirectToPage("./Index");

            int id = (int)TempData["SelectedGameId"];

            try
            {
                Game = await _game.GetByIdAsync(id);
                if (Game == null)
                    return RedirectToPage("./Index");
                Id = id;
            }
            catch (System.Exception)
            {
                return RedirectToPage("./Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToPage("/Login");

            if (HttpContext.Session.GetString("Role") != "Developer")
                return RedirectToPage("/Game/Index");

            try
            {
                await _game.DeleteGameAsync(Id);
                await _hubContext.Clients.All.SendAsync("ReceiveGameDeleted", "Game deleted successfully!");
                TempData["SuccessMessage"] = "Game deleted successfully!";
            }
            catch (System.Exception)
            {
                TempData["ErrorMessage"] = "Failed to delete the game. Please try again.";
            }

            return RedirectToPage("/Game/Index");
        }
    }
}
