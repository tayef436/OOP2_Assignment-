using System.Collections.Generic;
using System.Linq;

namespace ShopEase
{
    /// <summary>One line of the shopping cart. (Used fully from Lab 12; Session needs it now.)</summary>
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get { return UnitPrice * Quantity; } }
    }

    /// <summary>The customer's cart, kept in memory until checkout.</summary>
    public class Cart
    {
        private readonly List<CartItem> items = new List<CartItem>();

        public IEnumerable<CartItem> Items { get { return items; } }
        public int Count { get { return items.Count; } }
        public decimal Total { get { return items.Sum(i => i.LineTotal); } }

        // Adds the item (or increases its quantity) without going above the stock.
        public void Add(CartItem item, int stock)
        {
            CartItem existing = items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (existing == null)
            {
                item.Quantity = item.Quantity > stock ? stock : item.Quantity;
                items.Add(item);
            }
            else
            {
                existing.Quantity = existing.Quantity + item.Quantity > stock
                    ? stock
                    : existing.Quantity + item.Quantity;
            }
        }

        public void Remove(int productId)
        {
            items.RemoveAll(i => i.ProductId == productId);
        }
    }
}
