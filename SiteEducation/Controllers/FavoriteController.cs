using Microsoft.AspNetCore.Mvc;
using SiteEducation.Models;
using SiteEducation.Repositories;
using System.Runtime.CompilerServices;

namespace SiteEducation.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly IFavoritesRepository _favoritesRepository;
        private readonly IProductsRepository _productsRepository;

        public FavoriteController(IProductsRepository productsRepository, IFavoritesRepository favoritesRepository)
        {
            _productsRepository = productsRepository;
            _favoritesRepository = favoritesRepository;
        }
        public IActionResult Index()
        {
            var  favorites = _favoritesRepository.TryGetByUserId(Constants.UserId);
            return View(favorites);
        }
        public IActionResult Add(int productId)
        {
            var product = _productsRepository.TryGetById(productId);
            if (product == null)
            {
                return RedirectToAction("Index",  "Home");
            }
            _favoritesRepository.Add(product, Constants.UserId); 

            return RedirectToAction("Index");
        }
        public IActionResult Clear()
        {
            var favorites = _favoritesRepository.TryGetByUserId(Constants.UserId);
            if (favorites != null)
            {
                _favoritesRepository.Clear(Constants.UserId);
            }
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int productId) 
        {
            _favoritesRepository.Delete(productId, Constants.UserId);
            return RedirectToAction("Index");
        }
    }
}
