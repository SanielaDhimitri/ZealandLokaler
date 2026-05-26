using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ZealandLokaleBookinger.DBMethods;
using ZealandLokaleBookinger.Models;

namespace ZealandLokaleBookinger.Pages.LogInPage
{
    public class LogInFormModel : PageModel
    {
        private readonly DBMethodsUser _userService;

        public LogInFormModel(DBMethodsUser userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty, DataType(DataType.Password)]
        public string Password { get; set; }

        public string Message { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Role { get; set; } = "";

        public async Task<IActionResult> OnPostAsync()
        {
            List<Users> users =
                await _userService.ReadAllFromDBAsync();

            foreach (Users user in users)
            {
                if (Email == user.Email)
                {
                    if (user.Password == Password)
                    {
                        if (user.Role?.Name != Role)
                        {
                            Message = "Forkert login type!";
                            return Page();
                        }

                        var claims = new List<Claim>
                        {
                            new Claim(
                                ClaimTypes.NameIdentifier,
                                user.Id.ToString()),

                            new Claim(
                                ClaimTypes.Name,
                                user.Email),

                            new Claim(
                                ClaimTypes.Role,
                                user.Role?.Name ?? "")
                        };

                        var claimsIdentity = new ClaimsIdentity(
                            claims,
                            CookieAuthenticationDefaults.AuthenticationScheme
                        );

                        await HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(claimsIdentity)
                        );

                        if (user.Role?.Name == "Admin")
                        {
                            return RedirectToPage(
                                "/LogInPage/AdminDashBoard");
                        }
                        else
                        {
                            return RedirectToPage(
                                "/RoomsPage/GetAllRooms");
                        }
                    }
                }
            }

            Message = "Invalid attempt";

            return Page();
        }
    }
}