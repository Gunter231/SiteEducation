using Microsoft.AspNetCore.Mvc;
using SiteEducation.Repositories;

namespace SiteEducation.Controllers
{
    public class CartController(ICartsRepository cartRepository, IProductsRepository productsRepository) : Controller
    {
        public IActionResult Index()
        {
            var cart = cartRepository.TryGetByUserId(Constants.UserId);
            return View(cart);
        }
        public IActionResult Add(int productId)
        {
            var product = productsRepository.TryGetById(productId);

            if (product != null)
                cartRepository.Add(product, Constants.UserId);

            return RedirectToAction("Index");
        }
    }
}
