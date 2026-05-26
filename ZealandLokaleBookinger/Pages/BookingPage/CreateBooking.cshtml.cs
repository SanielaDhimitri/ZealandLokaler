using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Services;

namespace ZealandLokaleBookinger.Pages.BookingPage
{
    public class CreateBookingModel : PageModel
    
        {
            public List<Booking> ExistingBookings { get; set; }

            private readonly IService<Booking> _bookingService;
            private readonly IService<Room> _roomService;

            [BindProperty]
            public Booking Booking { get; set; }

            public Room Room { get; set; }

            public string ErrorMessage { get; set; }

            public CreateBookingModel(
                IService<Booking> bookingService,
                IService<Room> roomService)
            {
                _bookingService = bookingService;
                _roomService = roomService;
            }

            public async Task OnGetAsync(int roomId)
            {
                Room = await _roomService.GetByIdAsync(roomId);

                Booking = new Booking
                {
                    RoomId = roomId
                };

                ExistingBookings = (await _bookingService.GetAllAsync())
                    .Where(b => b.RoomId == roomId)
                    .OrderBy(b => b.Date)
                    .ThenBy(b => b.StartTime)
                    .ToList();
            }

            public async Task<IActionResult> OnPostAsync()
            {
                if (Booking == null)
                {
                    ModelState.AddModelError("", "Invalid booking data.");

                    return Page();
                }

                // CHECK ROOM EXISTS
                if (Booking.RoomId <= 0 ||
                    await _roomService.GetByIdAsync(Booking.RoomId) == null)
                {
                    ModelState.AddModelError("", "Selected room does not exist.");

                    return Page();
                }

                // CHECK LOGIN USER
                int userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier).Value);

                Booking.UserId = userId;
                if (Booking.StartTime >= Booking.EndTime)
                {
                    ErrorMessage =
                        "Sluttid skal være efter starttid.";

                    Room = await _roomService
                        .GetByIdAsync(Booking.RoomId);

                    ExistingBookings =
                        (await _bookingService.GetAllAsync())
                        .Where(b => b.RoomId == Booking.RoomId)
                        .ToList();

                    return Page();
                }
                if (Booking.Date.Date < DateTime.Today)
                {
                    ErrorMessage = "Du kan ikke booke en tidligere dato.";

                    Room = await _roomService
                        .GetByIdAsync(Booking.RoomId);

                    ExistingBookings =
                        (await _bookingService.GetAllAsync())
                        .Where(b => b.RoomId == Booking.RoomId)
                        .ToList();

                    return Page();
                }

                try
                {
                    var existingBookings =
                        await _bookingService.GetAllAsync();

                    // CHECK OVERLAP
                    bool overlap = existingBookings.Any(b =>
                        b.RoomId == Booking.RoomId &&
                        b.Date.Date == Booking.Date.Date &&
                        Booking.StartTime < b.EndTime &&
                        Booking.EndTime > b.StartTime
                    );

                    if (overlap)
                    {
                        ErrorMessage =
                            "Tiden er allerede booket.";

                        Room = await _roomService
                            .GetByIdAsync(Booking.RoomId);

                        ExistingBookings = existingBookings
                            .Where(b => b.RoomId == Booking.RoomId)
                            .ToList();

                        return Page();
                    }

                    // CREATE BOOKING
                    await _bookingService.CreateAsync(Booking);

                    return RedirectToPage(
                        "/BookingPage/MyBookings");
                }
                catch (Exception ex)
                {
                    ErrorMessage = ex.Message;

                    Room = await _roomService
                        .GetByIdAsync(Booking.RoomId);

                    ExistingBookings =
                        (await _bookingService.GetAllAsync())
                        .Where(b => b.RoomId == Booking.RoomId)
                        .ToList();

                    return Page();
                }
            }
        }
    }