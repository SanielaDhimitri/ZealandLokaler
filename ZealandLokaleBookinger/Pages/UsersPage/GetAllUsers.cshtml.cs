
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;
using Microsoft.AspNetCore.Authorization;

namespace ZealandLokaleBookinger.Pages.UsersPage
{
    [Authorize(Roles = "Admin")]
    public class GetAllUsersModel : PageModel
    {
        private readonly IService<Users> _service;

        public List<Users> Users { get; set; }

        public GetAllUsersModel(IService<Users> service)
        {
            _service = service;
        }

        public async Task OnGetAsync(string role)
        {
            var users = await _service.GetAllAsync();

            if (!string.IsNullOrEmpty(role))
            {
                Users = users
                    .Where(u => u.Role.Name == role)
                    .ToList();
            }
            else
            {
                Users = users;
            }
        }
    }
}