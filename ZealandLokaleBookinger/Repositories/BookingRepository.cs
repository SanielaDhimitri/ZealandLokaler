using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.DBMethods;

namespace ZealandLokaleBookinger.Repositories
{
    public class BookingRepository : IRepository<Booking>
    {
        private DBMethodsBooking _db;
        private DBMethodsBookingJoin _dbJoin;

        public BookingRepository(
            DBMethodsBooking db,
            DBMethodsBookingJoin dbJoin)
        {
            _db = db;
            _dbJoin = dbJoin;
        }

        // GET ALL
        public async Task<List<Booking>> GetAllAsync()
        {
            return await _dbJoin.ReadAllFromDBAsync();
        }

        // GET BY ID
        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _db.ReadFromDBAsync(id);
        }

        // CREATE
        public async Task CreateAsync(Booking booking)
        {
            await _db.WriteToDBAsync(booking);
        }

        // UPDATE
        public async Task UpdateAsync(Booking booking)
        {
            await _db.UpdateInDBAsync(booking);
        }

        // DELETE
        public async Task DeleteAsync(int id)
        {
            await _db.DeleteFromDBAsync(id);
        }
    }
}