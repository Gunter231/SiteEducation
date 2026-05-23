using SiteEducation.Models;

namespace SiteEducation.Repositories
{
    public interface ICartsRepository
    {
        void Add(Product product, string userId);
        void Clear(string userId);
        void Subtract(int productId, string userId);
        Cart? TryGetByUserId(string userId);
    }
}