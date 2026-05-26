//using Microsoft.Data.SqlClient;
//using ZealandLokaleBookinger.Models;

//namespace ZealandLokaleBookinger.DBMethods
//{
//    public class DBMethodsBookingJoin : DBMethodsBase<Booking>

//    {

//            public DBMethodsBookingJoin(IConfiguration config)
//                : base(config.GetConnectionString("DefaultConnection"), "Booking", "")
//            {
//            }


//        public override List<Booking> ReadAllFromDB()
//        {
//            List<Booking> data = new List<Booking>();

//            string query = @"
//SELECT 
//    b.Id,
//    b.Date,
//    b.StartTime,
//    b.EndTime,

//    u.Id AS UserId,
//    u.Name,
//    u.Email,
//    u.Password,

//    ro.Id AS RoleId,
//    ro.Name AS RoleName,

// r.Id AS RoomId,
//r.Number,
//r.Image,
//r.Description

//FROM Booking b

//JOIN Users u ON b.UserId = u.Id
//JOIN Role ro ON u.RoleId = ro.Id
//JOIN Room r ON b.RoomId = r.Id";

//            using SqlConnection conn = new SqlConnection(ConnectionString);
//            conn.Open();

//            SqlCommand cmd = new SqlCommand(query, conn);
//            SqlDataReader reader = cmd.ExecuteReader();

//            while (reader.Read())
//            {
//                data.Add(GetRow(reader));
//            }

//            return data;
//        }



//        protected override Booking GetRow(SqlDataReader reader)
//        {
//            Role role = new Role(
//       reader.GetInt32(reader.GetOrdinal("RoleId")),
//       reader.GetString(reader.GetOrdinal("RoleName"))
//   );

//            Users user = new Users(
//                reader.GetInt32(reader.GetOrdinal("UserId")),
//                reader.GetString(reader.GetOrdinal("Name")),
//                reader.GetString(reader.GetOrdinal("Email")),
//                reader.GetString(reader.GetOrdinal("Password")),
//                role
//            );

//            Room room = new Room(
//        reader.GetInt32(reader.GetOrdinal("RoomId")),
//        reader.GetString(reader.GetOrdinal("Number")),
//        reader.GetString(reader.GetOrdinal("Image")),
//        reader.GetString(reader.GetOrdinal("Description"))
//    );

//            Booking booking = new Booking
//            {
//                Id = reader.GetInt32(reader.GetOrdinal("Id")),
//                User = user,
//                Room = room,
//                Date = reader.GetDateTime(reader.GetOrdinal("Date")),
//                StartTime = reader.GetTimeSpan(reader.GetOrdinal("StartTime")),
//                EndTime = reader.GetTimeSpan(reader.GetOrdinal("EndTime"))
//            };

//            booking.UserId = user.Id;

//            booking.RoomId = room.Id;

//            return booking;
//        }
//        protected override void AddParameterValues(SqlCommand cmd, Booking booking)
//        {

//        }
//        public void UpdateInDB(Booking booking)
//        {
//            using (SqlConnection conn = new SqlConnection(ConnectionString))
//            {
//                conn.Open();

//                string query = "UPDATE Booking SET UserId=@UserId, RoomId=@RoomId, Date=@Date WHERE Id=@Id";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@Id", booking.Id);
//                    cmd.Parameters.AddWithValue("@UserId", booking.User.Id);
//                    cmd.Parameters.AddWithValue("@RoomId", booking.Room.Id);
//                    cmd.Parameters.AddWithValue("@Date", booking.Date);

//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }
//        public Booking GetById(int id)
//        {
//            using SqlConnection conn = new SqlConnection(ConnectionString);
//            conn.Open();

//            string query = @"
//SELECT 
//    b.Id,
//    b.Date,
//    b.StartTime,
//    b.EndTime,

//    u.Id AS UserId,
//    u.Name,
//    u.Email,
//    u.Password,

//    ro.Id AS RoleId,
//    ro.Name AS RoleName,

//  r.Id AS RoomId,
//r.Number,
//r.Image,
//r.Description

//FROM Booking b

//JOIN Users u ON b.UserId = u.Id
//JOIN Role ro ON u.RoleId = ro.Id 
//JOIN Room r ON b.RoomId = r.Id
//WHERE b.Id = @Id";

//            using SqlCommand cmd = new SqlCommand(query, conn);
//            cmd.Parameters.AddWithValue("@Id", id);

//            using SqlDataReader reader = cmd.ExecuteReader();

//            if (reader.Read())
//            {
//                return GetRow(reader);
//            }

//            return null;
//        }
//    }
//}





using Microsoft.Data.SqlClient;
using ZealandLokaleBookinger.Models;

namespace ZealandLokaleBookinger.DBMethods
{
    public class DBMethodsBookingJoin : DBMethodsBase<Booking>
    {
        public DBMethodsBookingJoin(IConfiguration config)
            : base(
                config.GetConnectionString("DefaultConnection"),
                "Booking",
                "")
        {
        }

        // READ ALL BOOKINGS
        public async Task<List<Booking>> ReadAllFromDBAsync()
        {
            List<Booking> data = new List<Booking>();

            string query = @"
SELECT 
    b.Id,
    b.Date,
    b.StartTime,
    b.EndTime,

    u.Id AS UserId,
    u.Name,
    u.Email,
    u.Password,

    ro.Id AS RoleId,
    ro.Name AS RoleName,

    r.Id AS RoomId,
    r.Number,
    r.Image,
    r.Description

FROM Booking b

JOIN Users u ON b.UserId = u.Id
JOIN Role ro ON u.RoleId = ro.Id
JOIN Room r ON b.RoomId = r.Id";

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

        protected override Booking GetRow(SqlDataReader reader)
        {
            Role role = new Role(
                reader.GetInt32(reader.GetOrdinal("RoleId")),
                reader.GetString(reader.GetOrdinal("RoleName"))
            );

            Users user = new Users(
                reader.GetInt32(reader.GetOrdinal("UserId")),
                reader.GetString(reader.GetOrdinal("Name")),
                reader.GetString(reader.GetOrdinal("Email")),
                reader.GetString(reader.GetOrdinal("Password")),
                role
            );

            Room room = new Room(
                reader.GetInt32(reader.GetOrdinal("RoomId")),
                reader.GetString(reader.GetOrdinal("Number")),
                reader.GetString(reader.GetOrdinal("Image")),
                reader.GetString(reader.GetOrdinal("Description"))
            );

            Booking booking = new Booking
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                User = user,
                Room = room,
                Date = reader.GetDateTime(reader.GetOrdinal("Date")),
                StartTime = reader.GetTimeSpan(reader.GetOrdinal("StartTime")),
                EndTime = reader.GetTimeSpan(reader.GetOrdinal("EndTime"))
            };

            booking.UserId = user.Id;
            booking.RoomId = room.Id;

            return booking;
        }

        protected override void AddParameterValues(
            SqlCommand cmd,
            Booking booking)
        {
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
    Date=@Date
WHERE Id=@Id";

            using SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Id", booking.Id);
            cmd.Parameters.AddWithValue("@UserId", booking.User.Id);
            cmd.Parameters.AddWithValue("@RoomId", booking.Room.Id);
            cmd.Parameters.AddWithValue("@Date", booking.Date);

            await cmd.ExecuteNonQueryAsync();
        }

        // GET BOOKING BY ID
        public async Task<Booking?> GetByIdAsync(int id)
        {
            using SqlConnection conn =
                new SqlConnection(ConnectionString);

            await conn.OpenAsync();

            string query = @"
SELECT 
    b.Id,
    b.Date,
    b.StartTime,
    b.EndTime,

    u.Id AS UserId,
    u.Name,
    u.Email,
    u.Password,

    ro.Id AS RoleId,
    ro.Name AS RoleName,

    r.Id AS RoomId,
    r.Number,
    r.Image,
    r.Description

FROM Booking b

JOIN Users u ON b.UserId = u.Id
JOIN Role ro ON u.RoleId = ro.Id 
JOIN Room r ON b.RoomId = r.Id

WHERE b.Id = @Id";

            using SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return GetRow(reader);
            }

            return null;
        }
    }
}