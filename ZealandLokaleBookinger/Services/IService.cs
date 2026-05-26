//using ZealandLokaleBookinger.Models;

//namespace ZealandLokaleBookinger.Services
//{
//    public interface IService<T>
//    {
//        List<T> GetAll();
//        T GetById(int id);
//        void Create(T entity);
//        void Update(T entity);
//        void Delete(int id);
//    }
//}


using ZealandLokaleBookinger.Models;

namespace ZealandLokaleBookinger.Services
{
    public interface IService<T>
    {
        Task<List<T>> GetAllAsync();

        Task<T> GetByIdAsync(int id);

        Task CreateAsync(T entity);

        Task UpdateAsync(T entity);

        Task DeleteAsync(int id);
    }
}