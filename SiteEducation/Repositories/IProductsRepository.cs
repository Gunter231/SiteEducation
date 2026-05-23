using SiteEducation.Models;

namespace SiteEducation.Repositories
{
    public interface IProductsRepository
    {
        List<Product> GetAll { get; }

        void Add(string name, decimal cost, string description);
        Product? TryGetById(int id);
    }
}