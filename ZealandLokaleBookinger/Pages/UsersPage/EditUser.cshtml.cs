using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.UsersPage
{
    public class EditUserModel : PageModel
    {
        private readonly IService<Users> _service;

        [BindProperty]
        public Users User { get; set; }

        public EditUserModel(IService<Users> service)
        {
            _service = service;
        }

        // LOAD DATA
        public async Task OnGetAsync(int id)
        {
            User = await _service.GetByIdAsync(id);
        }

        // SAVE UPDATE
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

            await _service.UpdateAsync(User);

            return RedirectToPage("GetAllUsers");
        }
    }
}