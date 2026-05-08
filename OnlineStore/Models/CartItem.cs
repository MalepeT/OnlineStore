using SQLite;

namespace OnlineStore.Models
{
    public class CartItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int UserId { get; set; }      // FK â†’ UserProfile.Id

        public int ProductId { get; set; }   // FK â†’ ShoppingItem.Id

        public string ProductName { get; set; } = "";

        public double Price { get; set; }

        public string Image { get; set; } = "";

        public int Quantity { get; set; }

        // Computed helper â€” not stored in DB
        [Ignore]
        public double Subtotal => Price * Quantity;
    }
}

