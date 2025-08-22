using BLL.Dtos;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameHub_TranPhamThaoNguyen_SE180486_3W.Pages.Game
{
    public class CreateModel : PageModel
    {
        private readonly IGameService _game;

        public CreateModel(IGameService game)
        {
            _game = game;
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

            await LoadDropdownData();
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
                var newGameId = await _game.CreateGameAsync(Input);
                TempData["SuccessMessage"] = "Game created successfully!";
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the game. Please try again.");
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
