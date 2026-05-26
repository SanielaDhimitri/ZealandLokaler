using ZealandLokaleBookinger.DBMethods;
using ZealandLokaleBookinger.Models;

namespace ZealandLokaleBookinger.Repositories
{
    public class RoomsRepository : IRepository<Room>
    {
        private readonly DBMethodsRoom _db;

        public RoomsRepository(DBMethodsRoom db)
        {
            _db = db;
        }

        // GET ALL
        public async Task<List<Room>> GetAllAsync()
        {
            return await _db.ReadAllFromDBAsync();
        }

        // GET BY ID
        public async Task<Room?> GetByIdAsync(int id)
        {
            return await _db.ReadFromDBAsync(id);
        }

        // CREATE
        public async Task CreateAsync(Room room)
        {
            await _db.WriteToDBAsync(room);
        }

        // UPDATE
        public async Task UpdateAsync(Room room)
        {
            await _db.UpdateInDBAsync(room);
        }

        // DELETE
        public async Task DeleteAsync(int id)
        {
            await _db.DeleteFromDBAsync(id);
        }
    }
}