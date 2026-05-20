using Microsoft.AspNetCore.Mvc;
using SiteEducation.Models;
using SiteEducation.Repositories;
namespace SiteEducation.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductsRepository _productsRepository;

        public ProductController(ProductsRepository productsRepository)
        {
            _productsRepository = productsRepository;
        }

        public IActionResult Index(int id)
        {
            var product = _productsRepository.TryGetById(id);
            return View(product);
        }
        public IActionResult Add(string name, decimal cost, string description)
        {
            _productsRepository.Add(name, cost, description);
            var products = _productsRepository.GetAll;
            return RedirectToAction("Index", "Home");
        }
    }
}
