using BLL.Dtos;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GameHub_TranPhamThaoNguyen_SE180486_3W.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IAccountService  _account;

        [BindProperty]
        public RegisterDto Input { get; set; } = new RegisterDto();

        public RegisterModel(IAccountService account)
        {
            _account = account;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _account.RegisterAsync(Input.Email, Input.PasswordHash);

            TempData["SuccessMessage"] = "Đăng ký thành công, vui lòng đăng nhập.";
            return RedirectToPage("/Account/Login");
        }
    }
}
