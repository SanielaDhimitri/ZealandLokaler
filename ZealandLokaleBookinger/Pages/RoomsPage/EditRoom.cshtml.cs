using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.RoomsPage
{
    public class EditRoomModel : PageModel
    {
        private readonly IService<Room> _service;
        private readonly IWebHostEnvironment _environment;

        [BindProperty]
        public Room Room { get; set; }

        [BindProperty]
        public IFormFile ImageFile { get; set; }

        public EditRoomModel(
            IService<Room> service,
            IWebHostEnvironment environment)
        {
            _service = service;
            _environment = environment;
        }

        // LOAD ROOM
        public async Task OnGetAsync(int id)
        {
            Room = await _service.GetByIdAsync(id);
        }

        // UPDATE ROOM
        public async Task<IActionResult> OnPostAsync()
        {
            // CHANGE IMAGE
            if (ImageFile != null)
            {
                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "Photo");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string extension =
                    Path.GetExtension(ImageFile.FileName);

                string fileName =
                    Guid.NewGuid().ToString() + extension;

                string filePath =
                    Path.Combine(folder, fileName);

                using (var stream =
                       new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                Room.Image = fileName;
            }

            await _service.UpdateAsync(Room);

            return RedirectToPage("AdminRooms");
        }
    }
}