//using Microsoft.Data.SqlClient;
//using ZealandLokaleBookinger.Models;

//namespace ZealandLokaleBookinger.DBMethods
//{
//    public class DBMethodsBooking : DBMethodsBase<Booking>
//    {
//        private DBMethodsUser _userDb;
//        private DBMethodsRoom _roomDb;

//        public DBMethodsBooking(
//          IConfiguration config,
//          DBMethodsUser userDb,
//          DBMethodsRoom roomDb)
//          : base(config.GetConnectionString("DefaultConnection"),
//                 "Booking",
//                 "(UserId, RoomId, Date, StartTime, EndTime) VALUES (@UserId, @RoomId, @Date, @StartTime, @EndTime)")
//        {
//            _userDb = userDb;
//            _roomDb = roomDb;
//        }

//        protected override Booking GetRow(SqlDataReader reader)
//        {
//            int id = reader.GetInt32(reader.GetOrdinal("Id"));
//            int userId = reader.GetInt32(reader.GetOrdinal("UserId"));
//            int roomId = reader.GetInt32(reader.GetOrdinal("RoomId"));

//            DateTime date =
//                reader.GetDateTime(reader.GetOrdinal("Date"));

//            TimeSpan startTime =
//                reader.GetTimeSpan(reader.GetOrdinal("StartTime"));

//            TimeSpan endTime =
//                reader.GetTimeSpan(reader.GetOrdinal("EndTime"));

//            return new Booking
//            {
//                Id = id,
//                UserId = userId,
//                RoomId = roomId,
//                Date = date,
//                StartTime = startTime,
//                EndTime = endTime
//            };
//        }

//        protected override void AddParameterValues(
//            SqlCommand cmd,
//            Booking booking)
//        {
//            cmd.Parameters.AddWithValue("@UserId", booking.UserId);

//            cmd.Parameters.AddWithValue("@RoomId", booking.RoomId);

//            cmd.Parameters.AddWithValue("@Date", booking.Date);

//            cmd.Parameters.AddWithValue("@StartTime", booking.StartTime);

//            cmd.Parameters.AddWithValue("@EndTime", booking.EndTime);
//        }

//        public void UpdateInDB(Booking booking)
//        {
//            using (SqlConnection conn =
//                   new SqlConnection(ConnectionString))
//            {
//                conn.Open();

//                string query = @"
//UPDATE Booking
//SET UserId=@UserId,
//    RoomId=@RoomId,
//    Date=@Date,
//    StartTime=@StartTime,
//    EndTime=@EndTime
//WHERE Id=@Id";

//                using (SqlCommand cmd =
//                       new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@Id", booking.Id);

//                    cmd.Parameters.AddWithValue("@UserId", booking.UserId);

//                    cmd.Parameters.AddWithValue("@RoomId", booking.RoomId);

//                    cmd.Parameters.AddWithValue("@Date", booking.Date);

//                    cmd.Parameters.AddWithValue("@StartTime", booking.StartTime);

//                    cmd.Parameters.AddWithValue("@EndTime", booking.EndTime);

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
    public class DBMethodsBooking : DBMethodsBase<Booking>
    {
        private DBMethodsUser _userDb;
        private DBMethodsRoom _roomDb;

        public DBMethodsBooking(
            IConfiguration config,
            DBMethodsUser userDb,
            DBMethodsRoom roomDb)
            : base(
                config.GetConnectionString("DefaultConnection"),
                "Booking",
                "(UserId, RoomId, Date, StartTime, EndTime) VALUES (@UserId, @RoomId, @Date, @StartTime, @EndTime)")
        {
            _userDb = userDb;
            _roomDb = roomDb;
        }

        protected override Booking GetRow(SqlDataReader reader)
        {
            int id = reader.GetInt32(reader.GetOrdinal("Id"));
            int userId = reader.GetInt32(reader.GetOrdinal("UserId"));
            int roomId = reader.GetInt32(reader.GetOrdinal("RoomId"));

            DateTime date =
                reader.GetDateTime(reader.GetOrdinal("Date"));

            TimeSpan startTime =
                reader.GetTimeSpan(reader.GetOrdinal("StartTime"));

            TimeSpan endTime =
                reader.GetTimeSpan(reader.GetOrdinal("EndTime"));

            return new Booking
            {
                Id = id,
                UserId = userId,
                RoomId = roomId,
                Date = date,
                StartTime = startTime,
                EndTime = endTime
            };
        }

        protected override void AddParameterValues(
            SqlCommand cmd,
            Booking booking)
        {
            cmd.Parameters.AddWithValue("@UserId", booking.UserId);

            cmd.Parameters.AddWithValue("@RoomId", booking.RoomId);

            cmd.Parameters.AddWithValue("@Date", booking.Date);

            cmd.Parameters.AddWithValue("@StartTime", booking.StartTime);

            cmd.Parameters.AddWithValue("@EndTime", booking.EndTime);
        }

        // UPDATE BOOKING
        public async Task UpdateInDBAsync(Booking booking)
        {
            using SqlConnection conn =
                new SqlConnection(ConnectionString);

            await conn.OpenAsync();

            string query = @"
UPDATE Booking
SET UserId=@UserId,
    RoomId=@RoomId,
    Date=@Date,
    StartTime=@StartTime,
    EndTime=@EndTime
WHERE Id=@Id";

            using SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Id", booking.Id);

            cmd.Parameters.AddWithValue("@UserId", booking.UserId);

            cmd.Parameters.AddWithValue("@RoomId", booking.RoomId);

            cmd.Parameters.AddWithValue("@Date", booking.Date);

            cmd.Parameters.AddWithValue("@StartTime", booking.StartTime);

            cmd.Parameters.AddWithValue("@EndTime", booking.EndTime);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}