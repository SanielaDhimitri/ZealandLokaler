namespace ZealandLokaleBookinger.Models
{
    public class Room : IHarId
    {

       
            public int Id { get; set; }

            public string Number { get; set; }

            public string Description { get; set; }

            public Room()
            {

            }

            public Room(int id,
                        string number,
                        string description)
            {
                Id = id;
                Number = number;
                Description = description;
            }
        }
    }
    
