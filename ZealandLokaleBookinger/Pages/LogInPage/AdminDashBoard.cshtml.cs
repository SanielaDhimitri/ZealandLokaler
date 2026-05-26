using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace ZealandLokaleBookinger.Pages.LogInPage
{
    [Authorize(Roles = "Admin")]
    public class AdminDashBoardModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
