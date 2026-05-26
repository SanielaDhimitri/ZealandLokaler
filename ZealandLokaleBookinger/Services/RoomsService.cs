//using ZealandLokaleBookinger.Models;
//using ZealandLokaleBookinger.Repositories;

//namespace ZealandLokaleBookinger.Services
//{

//    public class RoomsService : IService<Room>
//    {
//        private readonly IRepository<Room> _repo;

//        public RoomsService(IRepository<Room> repo)
//        {
//            _repo = repo;
//        }

//        public List<Room> GetAll()
//        {
//            return _repo.GetAll();
//        }

//        public Room GetById(int id)
//        {
//            return _repo.GetById(id);
//        }

//        public void Create(Room room)
//        {
//            _repo.Create(room);
//        }

//        public void Update(Room room)
//        {
//            _repo.Update(room);
//        }

//        public void Delete(int id)
//        {
//            _repo.Delete(id);
//        }
//    }
//}

using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Repositories;

namespace ZealandLokaleBookinger.Services
{
    public class RoomsService : IService<Room>
    {
        private readonly IRepository<Room> _repo;

        public RoomsService(IRepository<Room> repo)
        {
            _repo = repo;
        }

        // GET ALL
        public async Task<List<Room>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        // GET BY ID
        public async Task<Room> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        // CREATE
        public async Task CreateAsync(Room room)
        {
            await _repo.CreateAsync(room);
        }

        // UPDATE
        public async Task UpdateAsync(Room room)
        {
            await _repo.UpdateAsync(room);
        }

        // DELETE
        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}