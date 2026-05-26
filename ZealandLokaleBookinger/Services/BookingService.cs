//using ZealandLokaleBookinger.Models;
//using ZealandLokaleBookinger.Repositories;

//namespace ZealandLokaleBookinger.Services
//{

//        public class BookingService : IService<Booking>
//        {
//            private IRepository<Booking> _repo;

//            public BookingService(IRepository<Booking> repo)
//            {
//                _repo = repo;
//            }

//            public List<Booking> GetAll()
//            {
//                return _repo.GetAll();
//            }

//            public Booking GetById(int id)
//            {
//                return _repo.GetById(id);
//            }

//            public void Create(Booking booking)
//            {
//                _repo.Create(booking);
//            }

//            public void Update(Booking booking)
//            {
//                _repo.Update(booking);
//            }

//            public void Delete(int id)
//            {
//                _repo.Delete(id);
//            }
//        }
//    }


using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Repositories;

namespace ZealandLokaleBookinger.Services
{
    public class BookingService : IService<Booking>
    {
        private IRepository<Booking> _repo;

        public BookingService(IRepository<Booking> repo)
        {
            _repo = repo;
        }

        // GET ALL
        public async Task<List<Booking>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        // GET BY ID
        public async Task<Booking> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        // CREATE
        public async Task CreateAsync(Booking booking)
        {
            await _repo.CreateAsync(booking);
        }

        // UPDATE
        public async Task UpdateAsync(Booking booking)
        {
            await _repo.UpdateAsync(booking);
        }

        // DELETE
        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}