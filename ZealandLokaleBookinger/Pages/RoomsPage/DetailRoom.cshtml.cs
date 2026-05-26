using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.RoomsPage
{
    public class DetailRoomModel : PageModel
    {
        private readonly IService<Room> _service;

        public Room Room { get; set; }

        public DetailRoomModel(IService<Room> service)
        {
            _service = service;
        }

        public async Task OnGetAsync(int id)
        {
            Room = await _service.GetByIdAsync(id);
        }
    }
}