using SQLite;

namespace OnlineStore.Models
{
    public class ShoppingItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public double Price { get; set; }

        public string Image { get; set; } = "";

        public string Description { get; set; } = "";

        public int StockQuantity { get; set; }
    }
}

