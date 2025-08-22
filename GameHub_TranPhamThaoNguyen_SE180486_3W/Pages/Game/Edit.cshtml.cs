using BLL.Dtos;
using BLL.Services;
using GameHub_TranPhamThaoNguyen_SE180486_3W.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;

namespace GameHub_TranPhamThaoNguyen_SE180486_3W.Pages.Game
{
    public class EditModel : PageModel
    {
        private readonly IGameService _game;
        private readonly IHubContext<GameHub> _hubContext;

        public EditModel(IGameService game, IHubContext<GameHub> hubContext)
        {
            _game = game;
            _hubContext = hubContext;
        }

        [BindProperty]
        public GameDto Input { get; set; } = new GameDto();

        public SelectList DeveloperItems { get; set; } = new SelectList(new object[] { }, "Value", "Text");
        public SelectList CategoryItems { get; set; } = new SelectList(new object[] { }, "Value", "Text");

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
                var game = await _game.GetByIdAsync(id);
                if (game == null)
                    return RedirectToPage("./Index");

                Input = new GameDto
                {
                    GameId = game.GameId,
                    DeveloperId = game.DeveloperId,
                    CategoryId = game.CategoryId,
                    Title = game.Title ?? string.Empty,
                    Description = game.Description,
                    Price = game.Price,
                    ReleaseDate = game.ReleaseDate,
                    AgeRating = game.AgeRating,
                    GameSize = game.GameSize,
                    Version = game.Version,
                    IsActive = game.IsActive ?? true
                };

                await LoadDropdownData();
            }
            catch (Exception)
            {
                return RedirectToPage("./Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownData();
                return Page();
            }

            try
            {
                await _game.UpdateGameAsync(Input.GameId, Input);
                await _hubContext.Clients.All.SendAsync("ReceiveGameUpdated", "Game updated successfully!");
                TempData["SuccessMessage"] = "Game updated successfully!";
                return RedirectToPage("./Index");
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the game. Please try again.");
                await LoadDropdownData();
                return Page();
            }
        }

        private async Task LoadDropdownData()
        {
            try
            {
                var devs = await _game.GetAllDevAsync();
                DeveloperItems = new SelectList(devs, "DeveloperId", "DeveloperName");

                var cates = await _game.GetAllCateAsync();
                CategoryItems = new SelectList(cates, "CategoryId", "CategoryName");
            }
            catch
            {
                DeveloperItems = new SelectList(new object[] { }, "Value", "Text");
                CategoryItems = new SelectList(new object[] { }, "Value", "Text");
            }
        }
    }
}
