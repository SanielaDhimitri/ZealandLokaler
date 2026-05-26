namespace ZealandLokaleBookinger.Models
{
    public class Users : IHarId
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        public string Password { get; set; } = "";

        public Role? Role { get; set; }

        public Users()
        {
        }

        public Users(int id,
                     string name,
                     string email,
                     string password,
                     Role role)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
            Role = role;
        }
    }
}