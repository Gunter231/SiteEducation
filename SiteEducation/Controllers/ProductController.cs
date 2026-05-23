using Microsoft.AspNetCore.Mvc;
using SiteEducation.Models;
using SiteEducation.Repositories;
namespace SiteEducation.Controllers
{
    public class ProductController(IProductsRepository productsRepository) : Controller
    {
        public IActionResult Index(int id)
        {
            var product = productsRepository.TryGetById(id);
            return View(product);
        }
        public IActionResult Add(string name, decimal cost, string description)
        {
            productsRepository.Add(name, cost, description);
            var products = productsRepository.GetAll;
            return RedirectToAction("Index", "Home");
        }
    }
}
