using SiteEducation.Models;

namespace SiteEducation.Repositories
{
    public interface ICartsRepository
    {
        void Add(Product product, string userId);
        Cart? TryGetByUserId(string userId);
    }
}