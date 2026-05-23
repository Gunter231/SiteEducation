using SiteEducation.Models;

namespace SiteEducation.Repositories
{
    public interface IFavoritesRepository
    {
        Favorite? TryGetByUserId(string userId); 
        void Add(Product product, string UserId);
        void Delete(int ProductId, string UserId);
        void Clear(string UserId);
    }
}
