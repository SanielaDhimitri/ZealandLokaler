//using System.Runtime.CompilerServices;
//using ZealandLokaleBookinger.Models;
//using Microsoft.Data.SqlClient;

//namespace ZealandLokaleBookinger.DBMethods
//{
//    public abstract class DBMethodsBase<T> : IDBMethods<T> where T : IHarId
//    {
//        private string _tableName;
//        private string _parameterList;

//        protected string ConnectionString { get; }

//        public DBMethodsBase(string connectionString, string tableName, string parameterList)
//        {
//            ConnectionString = connectionString;
//            _tableName = tableName;
//            _parameterList = parameterList;
//        }

//        public virtual List<T> ReadAllFromDB()
//        {
//            List<T> data = new List<T>();
//            string queryStr = $"SELECT * FROM {_tableName}";

//            try
//            {
//                using SqlConnection connection = new SqlConnection(ConnectionString);
//                connection.Open();

//                SqlCommand cmd = new SqlCommand(queryStr, connection);
//                SqlDataReader reader = cmd.ExecuteReader();

//                while (reader.Read())
//                {
//                    data.Add(GetRow(reader));
//                }
//            }
//            catch (SqlException e)
//            {
//                SQLExceptionHandler(e);
//            }

//            return data;
//        }

//        public T? ReadFromDB(int id)
//        {
//            return ReadAllFromDB().FirstOrDefault(t => t.Id == id);
//        }


//        public void WriteToDB(T obj)
//        {
//            using (SqlConnection conn = new SqlConnection(ConnectionString))
//            {
//                conn.Open();

//                string query = $"INSERT INTO {_tableName} {_parameterList}";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    AddParameterValues(cmd, obj);
//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }


//        public int DeleteFromDB(int id)
//        {
//            string queryStr = $"DELETE FROM {_tableName} WHERE Id = {id}";

//            try
//            {
//                using SqlConnection connection = new SqlConnection(ConnectionString);
//                connection.Open();

//                SqlCommand cmd = new SqlCommand(queryStr, connection);

//                return cmd.ExecuteNonQuery();
//            }
//            catch (SqlException e)
//            {
//                SQLExceptionHandler(e);
//            }

//            return 0;
//        }

//        protected abstract T GetRow(SqlDataReader reader);
//        protected abstract void AddParameterValues(SqlCommand cmd, T t);

//        protected void SQLExceptionHandler(SqlException sqlEx, [CallerMemberName] string? caller = null)
//        {
//            Console.WriteLine($"SqlException i {caller} : {sqlEx.Message}");
//        }

//        protected int FindMaxId()
//        {
//            int maxId = ReadAllFromDB().Select(dr => dr.Id).DefaultIfEmpty(0).Max();
//            return maxId;
//        }
//    }
//}



using System.Runtime.CompilerServices;
using ZealandLokaleBookinger.Models;
using Microsoft.Data.SqlClient;

namespace ZealandLokaleBookinger.DBMethods
{
    public abstract class DBMethodsBase<T> : IDBMethods<T>
        where T : IHarId
    {
        private string _tableName;
        private string _parameterList;

        protected string ConnectionString { get; }

        public DBMethodsBase(
            string connectionString,
            string tableName,
            string parameterList)
        {
            ConnectionString = connectionString;
            _tableName = tableName;
            _parameterList = parameterList;
        }

        // READ ALL
        public virtual async Task<List<T>> ReadAllFromDBAsync()
        {
            List<T> data = new List<T>();

            string queryStr =
                $"SELECT * FROM {_tableName}";

            try
            {
                using SqlConnection connection =
                    new SqlConnection(ConnectionString);

                await connection.OpenAsync();

                SqlCommand cmd =
                    new SqlCommand(queryStr, connection);

                SqlDataReader reader =
                    await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    data.Add(GetRow(reader));
                }
            }
            catch (SqlException e)
            {
                SQLExceptionHandler(e);
            }

            return data;
        }

        // READ BY ID
        public virtual async Task<T?> ReadFromDBAsync(int id)
        {
            List<T> data =
                await ReadAllFromDBAsync();

            return data.FirstOrDefault(t => t.Id == id);
        }

        // CREATE
        public virtual async Task WriteToDBAsync(T obj)
        {

            if (obj is Booking item)



                if (item.Date == DateTime.MinValue ||
                item.StartTime == TimeSpan.Zero ||
                item.EndTime == TimeSpan.Zero)
            {
                throw new Exception("Du skal vælge dato og tid.");
            }

            using SqlConnection conn =
                new SqlConnection(ConnectionString);

            await conn.OpenAsync();

            string query =
                $"INSERT INTO {_tableName} {_parameterList}";

            using SqlCommand cmd =
                new SqlCommand(query, conn);

            AddParameterValues(cmd, obj);

            await cmd.ExecuteNonQueryAsync();
        }

        // DELETE
        public virtual async Task<int> DeleteFromDBAsync(int id)
        {
            string queryStr =
                $"DELETE FROM {_tableName} WHERE Id = {id}";

            try
            {
                using SqlConnection connection =
                    new SqlConnection(ConnectionString);

                await connection.OpenAsync();

                SqlCommand cmd =
                    new SqlCommand(queryStr, connection);

                return await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException e)
            {
                SQLExceptionHandler(e);
            }

            return 0;
        }

        protected abstract T GetRow(SqlDataReader reader);

        protected abstract void AddParameterValues(
            SqlCommand cmd,
            T t);

        protected void SQLExceptionHandler(
            SqlException sqlEx,
            [CallerMemberName] string? caller = null)
        {
            Console.WriteLine(
                $"SqlException i {caller} : {sqlEx.Message}");
        }

        // FIND MAX ID
        protected async Task<int> FindMaxIdAsync()
        {
            int maxId = (await ReadAllFromDBAsync())
                .Select(dr => dr.Id)
                .DefaultIfEmpty(0)
                .Max();

            return maxId;
        }
    }
}