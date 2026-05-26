namespace ZealandLokaleBookinger.Models
{
    public class Booking : IHarId
    {
        public int Id { get; set; }

        public int RoomId { get; set; }

        public int UserId { get; set; }

        public DateTime Date { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public Users User { get; set; }

        public Room Room { get; set; }

        public Booking()
        {
        }

        public Booking(int id,
                       Users user,
                       Room room,
                       DateTime date)
        {
            Id = id;
            User = user;
            Room = room;
            Date = date;
        }
    }
}