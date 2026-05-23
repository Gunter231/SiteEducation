using SiteEducation.Models;

namespace SiteEducation.Repositories
{
    public class InMemoryFavoritesRepository : IFavoritesRepository
    {
        private readonly List<Favorite> _favorites = [];
        public void Add(Product product, string UserId)
        {
            var favorite = TryGetByUserId(UserId);
            if (favorite == null)
            {
                favorite = new Favorite
                {
                    Id = Guid.NewGuid(),
                    UserId = UserId,
                    Items = [product]
                };
                _favorites.Add(favorite);
            }
            else
            {
                var existingFavoriteItem = favorite.Items.FirstOrDefault(x => x.Id == product.Id);

                if (existingFavoriteItem == null)
                {
                    favorite.Items.Add(product);
                }
            }
        }

        public void Clear(string UserId)
        {
            var favorite = TryGetByUserId(UserId);
            if (favorite != null)
            {
                _favorites.Remove(favorite);
            }

        }

        public void Delete(int ProductId, string UserId)
        {
            var favorite = TryGetByUserId(UserId);
            if (favorite != null)
            {
                favorite.Items.RemoveAll(x => x.Id == ProductId);
            }
        }

        public Favorite? TryGetByUserId(string userId)
        {
            return _favorites.FirstOrDefault(x => x.UserId == userId);
        }
    }
}
