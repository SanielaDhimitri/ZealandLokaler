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

            [BindProperty]
            public Room Room { get; set; }

            public CreateRoomModel(IService<Room> service)
            {
                _service = service;
            }

            public IActionResult OnGet() => Page();

            public async Task<IActionResult> OnPostAsync()
            {
                await _service.CreateAsync(Room);

                return RedirectToPage("AdminRooms");
            }
        }
    }