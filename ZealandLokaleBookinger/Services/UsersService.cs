//using ZealandLokaleBookinger.Models;
//using ZealandLokaleBookinger.Repositories;

//namespace ZealandLokaleBookinger.Services
//{

//    public class UsersService : IService<Users>
//    {
//        private readonly IRepository<Users> _repo;

//        public UsersService(IRepository<Users> repo)
//        {
//            _repo = repo;
//        }

//        public List<Users> GetAll()
//        {
//            return _repo.GetAll();
//        }

//        public Users GetById(int id)
//        {
//            return _repo.GetById(id);
//        }

//        public void Create(Users user)
//        {
//            _repo.Create(user);
//        }

//        public void Update(Users user)
//        {
//            _repo.Update(user);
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
    public class UsersService : IService<Users>
    {
        private readonly IRepository<Users> _repo;

        public UsersService(IRepository<Users> repo)
        {
            _repo = repo;
        }

        // GET ALL
        public async Task<List<Users>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        // GET BY ID
        public async Task<Users> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        // CREATE
        public async Task CreateAsync(Users user)
        {
            await _repo.CreateAsync(user);
        }

        // UPDATE
        public async Task UpdateAsync(Users user)
        {
            await _repo.UpdateAsync(user);
        }

        // DELETE
        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}