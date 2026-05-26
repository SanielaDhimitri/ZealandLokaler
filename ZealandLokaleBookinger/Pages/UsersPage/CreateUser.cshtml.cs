using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.UsersPage
{
    public class CreateUserModel : PageModel
    {
        private readonly IService<Users> _service;

        [BindProperty]
        public Users User { get; set; }

        public CreateUserModel(IService<Users> service)
        {
            _service = service;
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

            // Studerende
            if (User.Role.Id == 3 &&
                !User.Email.EndsWith("@edu.zealand.dk"))
            {
                ModelState.AddModelError("",
                    "Studerende skal bruge @edu.zealand.dk");

                return Page();
            }

            // Underviser
            if (User.Role.Id == 2 &&
                !User.Email.EndsWith("@zealand.dk"))
            {
                ModelState.AddModelError("",
                    "Underviser skal bruge @zealand.dk");

                return Page();
            }

            // Admin
            if (User.Role.Id == 1 &&
                !User.Email.EndsWith("@gmail.com"))
            {
                ModelState.AddModelError("",
                    "Admin skal bruge @gmail.com");

                return Page();
            }

            // Kun én admin
            if (User.Role.Id == 1)
            {
                var users = await _service.GetAllAsync();

                bool adminExists = users.Any(u => u.Role.Id == 1);

                if (adminExists)
                {
                    ModelState.AddModelError("",
                        "Der findes allerede en admin.");

                    return Page();
                }
            }

            await _service.CreateAsync(User);

            return RedirectToPage("GetAllUsers");
        }
    }
}