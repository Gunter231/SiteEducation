namespace SiteEducation.Models
{
    public class CartItem
    {
        public Guid Id { get; set; }
        public required Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal Cost => Product.Cost * Quantity;
    }
}
