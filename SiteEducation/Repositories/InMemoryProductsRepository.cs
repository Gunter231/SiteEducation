using SiteEducation.Models;

namespace SiteEducation.Repositories

{
    public class InMemoryProductsRepository : IProductsRepository
    {
        public int _instanceCounter = 0;
        private readonly List<Product> _products;
        public InMemoryProductsRepository()
        {
            _products =
            [
                new Product(++_instanceCounter, "Товар 1", 1000, "описание 1"),
                new Product(++_instanceCounter, "Товар 2", 2000, "описание 2"),
                new Product(++_instanceCounter, "Товар 3", 3000, "описание 3"),
                new Product(++_instanceCounter, "Товар 4", 4000, "описание 4")
            ];
        }
        public List<Product> GetAll => _products;
        public Product? TryGetById(int id)
        {
            return _products.FirstOrDefault(product => product.Id == id);
        }

        public void Add(string name, decimal cost, string description)
        {
            var Product = new Product(++_instanceCounter, name, cost, description);
            _products.Add(Product);
        }
    }
}
