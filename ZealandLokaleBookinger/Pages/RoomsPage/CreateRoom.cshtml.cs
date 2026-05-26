using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using ZealandLokaleBookinger.Services;
using ZealandLokaleBookinger.Models;

namespace ZealandLokaleBookinger.Pages.RoomsPage
{
    public class CreateRoomModel : PageModel
    {
        private readonly IService<Room> _service;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<CreateRoomModel> _logger;

        [BindProperty]
        public Room Room { get; set; }

        [BindProperty]
        public IFormFile ImageFile { get; set; }

        public CreateRoomModel(
            IService<Room> service,
            IWebHostEnvironment environment,
            ILogger<CreateRoomModel> logger)
        {
            _service = service;
            _environment = environment;
            _logger = logger;
        }

        public IActionResult OnGet() => Page();

        public async Task<IActionResult> OnPostAsync()
        {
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

            await _service.CreateAsync(Room);

            return RedirectToPage("AdminRooms");
        }
    }
}