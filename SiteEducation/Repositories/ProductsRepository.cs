using SiteEducation.Models;

namespace SiteEducation.Repositories

{

    public class ProductsRepository
    {
        public static int _instanceCounter = 0;
        private static readonly List<Product> _products =
            [

                new Product(++_instanceCounter, "Товар 1", 1000, "описание 1"),
                new Product(++_instanceCounter, "Товар 2", 2000, "описание 2"),
                new Product(++_instanceCounter, "Товар 3", 3000, "описание 3"),
                new Product(++_instanceCounter, "Товар 4", 4000, "описание 4")
            ];
        public static List<Product> GetAll => _products;
        public static Product? TryGetById(int id)
        {
            return _products.FirstOrDefault(product => product.Id == id);
        }

        internal static void Add(string name, decimal cost, string description)
        {
            var Product = new Product(++_instanceCounter, name, cost, description);
            _products.Add(Product);
        }
    }
}
