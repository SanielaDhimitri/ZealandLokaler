using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.BookingPage
{
    [Authorize]
    public class MyBookingsModel : PageModel
    {
        private readonly IService<Booking> _bookingService;

        public List<Booking> Bookings { get; set; }

        public MyBookingsModel(
            IService<Booking> bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task OnGetAsync()
        {
            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value);

            Bookings = (await _bookingService.GetAllAsync())
                .Where(b => b.UserId == userId)
                .ToList();
        }
    }
}