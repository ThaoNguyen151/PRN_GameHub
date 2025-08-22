using BLL.Dtos;
using BLL.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace GameHub_TranPhamThaoNguyen_SE180486_3W.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IAccountService _account;

        public LoginModel(IAccountService account)
        {
            _account = account;
        }

        [BindProperty]
        public LoginDto Input { get; set; } = new LoginDto();

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await _account.LoginAsync(Input.Email, Input.PasswordHash);
            if (user == null)
            {
                ErrorMessage = "Invalid Email or Password!";
                return Page();
            }

            // Lưu Session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Role", user.Role ?? "Player");

            // Thêm Claims cho Authentication cookie
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Email),
        new Claim(ClaimTypes.Role, user.Role ?? "Player")
    };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return RedirectToPage("/Game/Index");
        }
    }
}
