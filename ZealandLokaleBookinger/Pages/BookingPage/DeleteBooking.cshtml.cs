//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using ZealandLokaleBookinger.DBMethods;
//using ZealandLokaleBookinger.Models;

//namespace ZealandLokaleBookinger.Pages.BookingPage
//{
//    public class DeleteBookingModel : PageModel
//    {
//        private readonly DBMethodsBookingJoin _bookingJoin;

//        public Booking Booking { get; set; }

//        public DeleteBookingModel(DBMethodsBookingJoin bookingJoin)
//        {
//            _bookingJoin = bookingJoin;
//        }

//        // LOAD BOOKING
//        public async Task OnGetAsync(int id)
//        {
//            Booking = await Task.Run(() =>
//                _bookingJoin.GetById(id));
//        }

//        // DELETE BOOKING
//        public async Task<IActionResult> OnPostDeleteAsync(int id)
//        {
//            await Task.Run(() =>
//                _bookingJoin.DeleteFromDB(id));

//            return RedirectToPage("MyBookings");
//        }
//    }
//}


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandLokaleBookinger.DBMethods;
using ZealandLokaleBookinger.Models;

namespace ZealandLokaleBookinger.Pages.BookingPage
{
    public class DeleteBookingModel : PageModel
    {
        private readonly DBMethodsBookingJoin _bookingJoin;

        public Booking Booking { get; set; }

        public DeleteBookingModel(DBMethodsBookingJoin bookingJoin)
        {
            _bookingJoin = bookingJoin;
        }

        // LOAD BOOKING
        public async Task OnGetAsync(int id)
        {
            Booking = await _bookingJoin.GetByIdAsync(id);
        }

        // DELETE BOOKING
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _bookingJoin.DeleteFromDBAsync(id);

            if (User.IsInRole("Admin"))
            {
                return RedirectToPage("/BookingPage/GetAllBookings");
            }

            return RedirectToPage("/BookingPage/MyBookings");
        }
    }
}