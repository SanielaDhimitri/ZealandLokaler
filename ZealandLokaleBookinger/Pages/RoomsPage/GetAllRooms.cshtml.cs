using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.RoomsPage
{
    public class GetAllRoomsModel : PageModel
    {
        private readonly IService<Room> _service;

        public List<Room> Rooms { get; set; }

        [BindProperty]
        public string SearchString { get; set; }

        public GetAllRoomsModel(IService<Room> service)
        {
            _service = service;
        }

        // GET ALL
        public async Task OnGetAsync()
        {
            Rooms = await _service.GetAllAsync();
        }

        // SEARCH
        public async Task OnPostSearchAsync()
        {
            Rooms = await _service.GetAllAsync();

            if (!string.IsNullOrEmpty(SearchString))
            {
                Rooms = Rooms
                    .Where(r => r.Number.Contains(SearchString))
                    .ToList();
            }
        }

        // SORT ID ASC
        public async Task OnGetSortByIdAsync()
        {
            Rooms = (await _service.GetAllAsync())
                .OrderBy(r => r.Id)
                .ToList();
        }

        // SORT ID DESC
        public async Task OnGetSortByIdDescendingAsync()
        {
            Rooms = (await _service.GetAllAsync())
                .OrderByDescending(r => r.Id)
                .ToList();
        }

        // SORT NUMBER ASC
        public async Task OnGetSortByNumberAsync()
        {
            Rooms = (await _service.GetAllAsync())
                .OrderBy(r => r.Number)
                .ToList();
        }

        // SORT NUMBER DESC
        public async Task OnGetSortByNumberDescendingAsync()
        {
            Rooms = (await _service.GetAllAsync())
                .OrderByDescending(r => r.Number)
                .ToList();
        }
    }
}