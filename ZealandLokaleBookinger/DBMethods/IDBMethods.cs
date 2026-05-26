//namespace ZealandLokaleBookinger.DBMethods
//{
//    public interface IDBMethods<T> 
//    {
  
//            List<T> ReadAllFromDB();

//            T? ReadFromDB(int id);

//            void WriteToDB(T obj);

//            int DeleteFromDB(int id);
        
//    }
//}



namespace ZealandLokaleBookinger.DBMethods
{
    public interface IDBMethods<T>
    {
        Task<List<T>> ReadAllFromDBAsync();

        Task<T?> ReadFromDBAsync(int id);

        Task WriteToDBAsync(T obj);

        Task<int> DeleteFromDBAsync(int id);
    }
}