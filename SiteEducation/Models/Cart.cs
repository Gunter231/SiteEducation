namespace SiteEducation.Models
{
    public class Cart
    {
        public Guid Id { get; set; }
        public required string UserId { get; set; }
        public required List<CartItem> Items { get; set; }

        public decimal TotalCost => Items.Sum(item => item.Cost);
    }
}
