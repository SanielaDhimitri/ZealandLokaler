using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.Bookings
{
    [Authorize(Roles = "Admin")]
    public class GetAllBookingsModel : PageModel
    {
        private readonly IService<Booking> _service;

        public List<Booking> Bookings { get; set; }

        public GetAllBookingsModel(IService<Booking> service)
        {
            _service = service;
        }

        public async Task OnGetAsync()
        {
            Bookings = await _service.GetAllAsync();
        }
    }
}