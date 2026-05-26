using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.RoomsPage
{
    public class AdminRoomsModel : PageModel
    {
        private readonly IService<Room> _roomService;

        public AdminRoomsModel(IService<Room> roomService)
        {
            _roomService = roomService;
        }

        public List<Room> Rooms { get; set; }

        public async Task OnGetAsync()
        {
            Rooms = await _roomService.GetAllAsync();
        }
    }
}