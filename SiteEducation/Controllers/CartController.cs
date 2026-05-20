using Microsoft.AspNetCore.Mvc;
using SiteEducation.Repositories;

namespace SiteEducation.Controllers
{
    public class CartController : Controller
    {
        private readonly CartsRepository _cartRepository;
        private readonly ProductsRepository _productsRepository;

        public CartController(CartsRepository cartRepository, ProductsRepository productsRepository)
        {
            _cartRepository = cartRepository;
            _productsRepository = productsRepository;
        }
        public IActionResult Index()
        {
            var cart = _cartRepository.TryGetByUserId(Constants.UserId);
            return View(cart);
        }
        public IActionResult Add(int productId)
        {
            var product = _productsRepository.TryGetById(productId);

            if (product != null)
                _cartRepository.Add(product, Constants.UserId);

            return RedirectToAction("Index");
        }
    }
}
