using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.RoomsPage
{
    public class DeleteRoomModel : PageModel
    {
        private readonly IService<Room> _service;

        public Room Room { get; set; }

        public DeleteRoomModel(IService<Room> service)
        {
            _service = service;
        }

        // LOAD ROOM
        public async Task OnGetAsync(int id)
        {
            Room = await _service.GetByIdAsync(id);
        }

        // DELETE ROOM
        public async Task<IActionResult> OnPostAsync(int id)
        {
            await _service.DeleteAsync(id);

            return RedirectToPage("/RoomsPage/AdminRooms");
        }
    }
}