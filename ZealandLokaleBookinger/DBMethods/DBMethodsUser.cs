//using Microsoft.Data.SqlClient;
//using System.Xml.Linq;
//using ZealandLokaleBookinger.Models;

//namespace ZealandLokaleBookinger.DBMethods
//{
//    public class DBMethodsUser : DBMethodsBase<Users>
//    {
//        public DBMethodsUser(IConfiguration config)
//   : base(
//    config.GetConnectionString("DefaultConnection"),
//    "Users",
//    "(Name, Email, Password, RoleId) VALUES (@Name, @Email, @Password, @RoleId)"
//)
//        {
//        }



//        public override List<Users> ReadAllFromDB()
//        {
//            List<Users> data = new List<Users>();

//            string query = @"
//    SELECT
//        u.Id,
//        u.Name,
//        u.Email,
//        u.Password,
//        r.Id AS RoleId,
//        r.Name AS RoleName
//    FROM Users u
//    JOIN Role r ON u.RoleId = r.Id";

//            using SqlConnection conn =
//                new SqlConnection(ConnectionString);

//            conn.Open();

//            SqlCommand cmd = new SqlCommand(query, conn);

//            SqlDataReader reader = cmd.ExecuteReader();

//            while (reader.Read())
//            {
//                data.Add(GetRow(reader));
//            }

//            return data;
//        }

//        protected override Users GetRow(SqlDataReader reader)
//        {
//            int id = reader.GetInt32(reader.GetOrdinal("Id"));
//            string name = reader.GetString(reader.GetOrdinal("Name"));
//            string email = reader.GetString(reader.GetOrdinal("Email"));
//            string password = reader.GetString(reader.GetOrdinal("Password"));

//            int roleId = reader.GetInt32(reader.GetOrdinal("RoleId"));
//            string roleName = reader.GetString(reader.GetOrdinal("RoleName"));

//            Role role = new Role(roleId, roleName);

//            return new Users(id, name, email, password, role);
//        }

//        protected override void AddParameterValues(SqlCommand cmd, Users user)
//        {
//            cmd.Parameters.AddWithValue("@Name", user.Name);
//            cmd.Parameters.AddWithValue("@Email", user.Email);
//            cmd.Parameters.AddWithValue("@Password", user.Password);
//            cmd.Parameters.AddWithValue("@RoleId", user.Role.Id);
//        }
//        public void UpdateInDB(Users user)
//        {
//            using (SqlConnection conn = new SqlConnection(ConnectionString))
//            {
//                conn.Open();
//                string query = @"UPDATE Users
//SET
//    Name=@Name,
//    Email=@Email,
//    Password=@Password,
//    RoleId=@RoleId
//WHERE Id=@Id";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@Id", user.Id);
//                    cmd.Parameters.AddWithValue("@Name", user.Name);
//                    cmd.Parameters.AddWithValue("@Email", user.Email);
//                    cmd.Parameters.AddWithValue("@Password", user.Password);
//                    cmd.Parameters.AddWithValue("@RoleId", user.Role.Id);

//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }
//    }
//}




using Microsoft.Data.SqlClient;
using ZealandLokaleBookinger.Models;

namespace ZealandLokaleBookinger.DBMethods
{
    public class DBMethodsUser : DBMethodsBase<Users>
    {
        public DBMethodsUser(IConfiguration config)
            : base(
                config.GetConnectionString("DefaultConnection"),
                "Users",
                "(Name, Email, Password, RoleId) VALUES (@Name, @Email, @Password, @RoleId)"
            )
        {
        }

        // READ ALL USERS
        public async Task<List<Users>> ReadAllFromDBAsync()
        {
            List<Users> data = new List<Users>();

            string query = @"
                SELECT
                    u.Id,
                    u.Name,
                    u.Email,
                    u.Password,
                    r.Id AS RoleId,
                    r.Name AS RoleName
                FROM Users u
                JOIN Role r ON u.RoleId = r.Id";

            using SqlConnection conn =
                new SqlConnection(ConnectionString);

            await conn.OpenAsync();

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                data.Add(GetRow(reader));
            }

            return data;
        }

        protected override Users GetRow(SqlDataReader reader)
        {
            int id = reader.GetInt32(reader.GetOrdinal("Id"));
            string name = reader.GetString(reader.GetOrdinal("Name"));
            string email = reader.GetString(reader.GetOrdinal("Email"));
            string password = reader.GetString(reader.GetOrdinal("Password"));

            int roleId = reader.GetInt32(reader.GetOrdinal("RoleId"));
         
            string roleName = "Unknown";

            try
            {
                roleName = reader.GetString(reader.GetOrdinal("RoleName"));
            }
            catch
            {
            }

            Role role = new Role(roleId, roleName);

            return new Users(id, name, email, password, role);
        }

        protected override void AddParameterValues(SqlCommand cmd, Users user)
        {
            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@RoleId", user.Role.Id);
        }

        // UPDATE USER
        public async Task UpdateInDBAsync(Users user)
        {
            using SqlConnection conn =
                new SqlConnection(ConnectionString);

            await conn.OpenAsync();

            string query = @"
                UPDATE Users
                SET
                    Name=@Name,
                    Email=@Email,
                    Password=@Password,
                    RoleId=@RoleId
                WHERE Id=@Id";

            using SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Id", user.Id);
            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@RoleId", user.Role.Id);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}