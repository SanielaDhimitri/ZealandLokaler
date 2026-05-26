using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.UsersPage
{
    public class DeleteUserModel : PageModel
    {
        private readonly IService<Users> _service;

        public Users User { get; set; }

        public DeleteUserModel(IService<Users> service)
        {
            _service = service;
        }

        // LOAD USER FOR CONFIRMATION
        public async Task OnGetAsync(int id)
        {
            User = await _service.GetByIdAsync(id);
        }

        // DELETE AFTER CONFIRMATION
        public async Task<IActionResult> OnPostAsync(int id)
        {
            await _service.DeleteAsync(id);

            return RedirectToPage("GetAllUsers");
        }
    }
}