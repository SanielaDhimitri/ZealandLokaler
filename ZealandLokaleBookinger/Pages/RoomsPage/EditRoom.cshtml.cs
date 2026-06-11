using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.RoomsPage
{
    public class EditRoomModel : PageModel
    {
        private readonly IService<Room> _service;

        [BindProperty]
        public Room Room { get; set; }

        public EditRoomModel(IService<Room> service)
        {
            _service = service;
        }

        // LOAD ROOM
        public async Task OnGetAsync(int id)
        {
            Room = await _service.GetByIdAsync(id);
        }

        // UPDATE ROOM
        public async Task<IActionResult> OnPostAsync()
        {
            await _service.UpdateAsync(Room);

            return RedirectToPage("AdminRooms");
        }
    }
}