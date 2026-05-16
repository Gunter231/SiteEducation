using Microsoft.AspNetCore.Mvc;
using SiteEducation.Models;
using SiteEducation.Repositories;
namespace SiteEducation.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index(int id)
        {
            var product = ProductsRepository.TryGetById(id);
            return View(product);
        }
        public IActionResult Add(string name, decimal cost, string description)
        {
            ProductsRepository.Add(name, cost, description);
            var products = ProductsRepository.GetAll;
            return RedirectToAction("Index", "Home");
        }
    }
}
