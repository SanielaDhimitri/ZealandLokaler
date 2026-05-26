//using Microsoft.Data.SqlClient;
//using ZealandLokaleBookinger.Models;
//using static System.Net.Mime.MediaTypeNames;

//namespace ZealandLokaleBookinger.DBMethods
//{
//    public class DBMethodsRoom : DBMethodsBase<Room>
//    {

//      public DBMethodsRoom(IConfiguration config)
//    : base(config.GetConnectionString("DefaultConnection"),
//           "Room",
//           "(Number, Image, Description) VALUES (@Number, @Image, @Description)")
//        {
//        }
//        protected override Room GetRow(SqlDataReader reader)
//        {
//            int id = reader.GetInt32(reader.GetOrdinal("Id"));
//            string number = reader.GetString(reader.GetOrdinal("Number"));
//            string description = reader.GetString(reader.GetOrdinal("Description"));
//            string image = reader.GetString(reader.GetOrdinal("Image"));
//            return new Room(id, number, image, description);
//        }


//          protected override void AddParameterValues(SqlCommand cmd, Room room)
//        {
//            cmd.Parameters.AddWithValue("@Number", room.Number);
//            cmd.Parameters.AddWithValue("@Image", room.Image);
//            cmd.Parameters.AddWithValue("@Description", room.Description);
//        }


//        public void UpdateInDB(Room room)
//        {
//            using (SqlConnection conn = new SqlConnection(ConnectionString))
//            {
//                conn.Open();

//                string query = @"
//        UPDATE Room
//        SET Number=@Number,
//            Image=@Image,
//            Description=@Description
//        WHERE Id=@Id";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@Id", room.Id);
//                    cmd.Parameters.AddWithValue("@Number", room.Number);
//                    cmd.Parameters.AddWithValue("@Image", room.Image);
//                    cmd.Parameters.AddWithValue("@Description", room.Description);

//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }
//    }
//        }



using Microsoft.Data.SqlClient;
using ZealandLokaleBookinger.Models;

namespace ZealandLokaleBookinger.DBMethods
{
    public class DBMethodsRoom : DBMethodsBase<Room>
    {
        public DBMethodsRoom(IConfiguration config)
            : base(
                config.GetConnectionString("DefaultConnection"),
                "Room",
                "(Number, Image, Description) VALUES (@Number, @Image, @Description)")
        {
        }

        protected override Room GetRow(SqlDataReader reader)
        {
            int id = reader.GetInt32(reader.GetOrdinal("Id"));
            string number = reader.GetString(reader.GetOrdinal("Number"));
            string description = reader.GetString(reader.GetOrdinal("Description"));
            string image = reader.GetString(reader.GetOrdinal("Image"));

            return new Room(id, number, image, description);
        }

        protected override void AddParameterValues(SqlCommand cmd, Room room)
        {
            cmd.Parameters.AddWithValue("@Number", room.Number);
            cmd.Parameters.AddWithValue("@Image", room.Image);
            cmd.Parameters.AddWithValue("@Description", room.Description);
        }

        // UPDATE ROOM
        public async Task UpdateInDBAsync(Room room)
        {
            using SqlConnection conn =
                new SqlConnection(ConnectionString);

            await conn.OpenAsync();

            string query = @"
                UPDATE Room
                SET Number=@Number,
                    Image=@Image,
                    Description=@Description
                WHERE Id=@Id";

            using SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Id", room.Id);
            cmd.Parameters.AddWithValue("@Number", room.Number);
            cmd.Parameters.AddWithValue("@Image", room.Image);
            cmd.Parameters.AddWithValue("@Description", room.Description);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}