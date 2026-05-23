using Microsoft.AspNetCore.Http.Features;

namespace SiteEducation.Models
{
    public class Cart
    {
        public Guid Id { get; set; }

        public  string UserId { get; set; }

        public  List<CartItem> Items { get; set; }

        public decimal TotalCost => Items.Sum(item => item.Cost);

        public int Quantity => Items.Sum(item => item.Quantity);
    }
    public class CartItem
    {
        public Guid Id { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal Cost => Product.Cost * Quantity;
    }
}
