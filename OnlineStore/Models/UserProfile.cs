using SQLite;

namespace OnlineStore.Models
{
    public class UserProfile
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Surname { get; set; } = "";

        public string Email { get; set; } = "";

        public string Bio { get; set; } = "";

        public string ImagePath { get; set; } = "";
    }
}

