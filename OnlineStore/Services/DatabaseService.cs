using SQLite;
using OnlineStore.Models;

namespace OnlineStore.Services
{
    public class DatabaseService
    {
        private SQLiteConnection _db;

        public DatabaseService()
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "onlinestore.db");
            _db = new SQLiteConnection(dbPath);

            _db.CreateTable<ShoppingItem>();
            _db.CreateTable<CartItem>();
            _db.CreateTable<UserProfile>();

            SeedItems();
        }

        // ─── SEED DATA ────────────────────────────────────────────────────────────

        private void SeedItems()
        {
            if (_db.Table<ShoppingItem>().Count() > 0)
                return;

            // Place these images in Resources/Images in your MAUI project
            var items = new List<ShoppingItem>
            {
                new ShoppingItem
                {
                    Name = "Baby Oil",
                    Price = 59.99,
                    Image = "oil.jpg",
                    Description = "Gentle moisturising oil for soft baby skin",
                    StockQuantity = 20
                },
                new ShoppingItem
                {
                    Name = "Baby Lotion",
                    Price = 79.99,
                    Image = "lotion.jpg",
                    Description = "Nourishing daily lotion, dermatologist tested",
                    StockQuantity = 15
                },
                new ShoppingItem
                {
                    Name = "Baby Shampoo",
                    Price = 89.99,
                    Image = "shampoo.jpg",
                    Description = "Tear-free gentle shampoo for delicate hair",
                    StockQuantity = 18
                },
                new ShoppingItem
                {
                    Name = "Baby Powder",
                    Price = 49.99,
                    Image = "powder.jpg",
                    Description = "Soft talc-free powder for freshness all day",
                    StockQuantity = 25
                },
                new ShoppingItem
                {
                    Name = "Nappy Pack",
                    Price = 149.99,
                    Image = "nappy.jpg",        
                    Description = "Ultra-absorbent nappies, pack of 40",
                    StockQuantity = 30
                },
                new ShoppingItem
                {
                    Name = "Baby Wipes",
                    Price = 39.99,
                    Image = "wipes.jpg",
                    Description = "Alcohol-free sensitive skin wipes, 80 pack",
                    StockQuantity = 40
                },
                new ShoppingItem
                {
                    Name = "Baby Blanket",
                    Price = 129.99,
                    Image = "blanket.jpg",
                    Description = "Super soft fleece blanket, keeps baby cozy",
                    StockQuantity = 12
                },
                new ShoppingItem
                {
                    Name = "Feeding Spoons",
                    Price = 59.99,
                    Image = "spoons.jpg",
                    Description = "BPA-free silicone spoon set, 4 pieces",
                    StockQuantity = 22
                },
                new ShoppingItem
                {
                    Name = "Baby Bottle",
                    Price = 99.99,
                    Image = "bottle.jpg",
                    Description = "Anti-colic wide-neck feeding bottle 260ml",
                    StockQuantity = 16
                },
                new ShoppingItem
                {
                    Name = "Soft Toy Bear",
                    Price = 199.99,
                    Image = "bear.jpg",
                    Description = "Plush teddy bear, machine washable",
                    StockQuantity = 8
                },
            };

            _db.InsertAll(items);
        }

        // ─── SHOPPING ITEMS ───────────────────────────────────────────────────────

        public List<ShoppingItem> GetItems()
        {
            return _db.Table<ShoppingItem>().ToList();
        }

        public List<ShoppingItem> SearchItems(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return GetItems();

            string q = query.ToLower();
            return _db.Table<ShoppingItem>()
                      .ToList()
                      .Where(i => i.Name.ToLower().Contains(q) ||
                                  i.Description.ToLower().Contains(q))
                      .ToList();
        }

        // ─── CART ─────────────────────────────────────────────────────────────────

        public List<CartItem> GetCartItems()
        {
            var profile = GetProfile();
            int userId = profile?.Id ?? 0;
            return _db.Table<CartItem>().Where(c => c.UserId == userId).ToList();
        }

        /// <summary>
        /// Returns true if added successfully, false if stock exceeded.
        /// </summary>
        public bool AddToCart(ShoppingItem item)
        {
            var profile = GetProfile();
            int userId = profile?.Id ?? 0;

            var existing = _db.Table<CartItem>()
                              .FirstOrDefault(c => c.ProductId == item.Id && c.UserId == userId);

            int currentQty = existing?.Quantity ?? 0;

            if (currentQty >= item.StockQuantity)
                return false;

            if (existing != null)
            {
                existing.Quantity += 1;
                _db.Update(existing);
            }
            else
            {
                _db.Insert(new CartItem
                {
                    UserId = userId,
                    ProductId = item.Id,
                    ProductName = item.Name,
                    Price = item.Price,
                    Image = item.Image,
                    Quantity = 1
                });
            }

            item.StockQuantity -= 1;
            _db.Update(item);

            return true;
        }

        public bool IncreaseQuantity(CartItem cartItem)
        {
            var product = _db.Table<ShoppingItem>().FirstOrDefault(s => s.Id == cartItem.ProductId);
            if (product == null || product.StockQuantity <= 0)
                return false;

            cartItem.Quantity += 1;
            _db.Update(cartItem);

            product.StockQuantity -= 1;
            _db.Update(product);

            return true;
        }

        public bool DecreaseQuantity(CartItem cartItem)
        {
            if (cartItem.Quantity <= 1)
            {
                RemoveCartItem(cartItem);
                return true;
            }

            var product = _db.Table<ShoppingItem>().FirstOrDefault(s => s.Id == cartItem.ProductId);
            if (product != null)
            {
                product.StockQuantity += 1;
                _db.Update(product);
            }

            cartItem.Quantity -= 1;
            _db.Update(cartItem);

            return true;
        }

        public void RemoveCartItem(CartItem item)
        {
            var product = _db.Table<ShoppingItem>().FirstOrDefault(s => s.Id == item.ProductId);
            if (product != null)
            {
                product.StockQuantity += item.Quantity;
                _db.Update(product);
            }

            _db.Delete(item);
        }

        public void ClearCart()
        {
            var profile = GetProfile();
            int userId = profile?.Id ?? 0;

            var items = _db.Table<CartItem>().Where(c => c.UserId == userId).ToList();
            foreach (var item in items)
                _db.Delete(item);
        }

        public double GetCartTotal()
        {
            return GetCartItems().Sum(c => c.Price * c.Quantity);
        }

        // ─── PROFILE ──────────────────────────────────────────────────────────────

        public UserProfile GetProfile()
        {
            return _db.Table<UserProfile>().FirstOrDefault();
        }

        public void SaveProfile(UserProfile profile)
        {
            if (profile.Id == 0)
                _db.Insert(profile);
            else
                _db.Update(profile);
        }

        public bool HasProfile()
        {
            var p = GetProfile();
            return p != null && !string.IsNullOrWhiteSpace(p.Name) && !string.IsNullOrWhiteSpace(p.Email);
        }
    }
}

