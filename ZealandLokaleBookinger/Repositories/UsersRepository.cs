using ZealandLokaleBookinger.DBMethods;
using ZealandLokaleBookinger.Models;

namespace ZealandLokaleBookinger.Repositories
{
    public class UsersRepository : IRepository<Users>
    {
        private readonly DBMethodsUser _db;

        public UsersRepository(DBMethodsUser db)
        {
            _db = db;
        }

        // GET ALL
        public async Task<List<Users>> GetAllAsync()
        {
            return await _db.ReadAllFromDBAsync();
        }

        // GET BY ID
        public async Task<Users?> GetByIdAsync(int id)
        {
            return await _db.ReadFromDBAsync(id);
        }

        // CREATE
        public async Task CreateAsync(Users user)
        {
            await _db.WriteToDBAsync(user);
        }

        // UPDATE
        public async Task UpdateAsync(Users user)
        {
            await _db.UpdateInDBAsync(user);
        }

        // DELETE
        public async Task DeleteAsync(int id)
        {
            await _db.DeleteFromDBAsync(id);
        }
    }
}