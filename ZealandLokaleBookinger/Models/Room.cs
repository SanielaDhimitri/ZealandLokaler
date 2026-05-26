namespace ZealandLokaleBookinger.Models
{
    public class Room : IHarId
    {
        public int Id { get; set; }

        public string Number { get; set; }

        public string Image { get; set; }

        public string Description { get; set; }

        public Room()
        {

        }

        public Room(int id,
                    string number,
                    string image,
                    string description)
        {
            Id = id;
            Number = number;
            Image = image;
            Description = description;
        }
    }
}