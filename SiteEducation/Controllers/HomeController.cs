using System.Diagnostics;
using System.Security.AccessControl;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using SiteEducation.Models;
using SiteEducation.Repositories;

namespace SiteEducation.Controllers
{
    public class HomeController(IProductsRepository productsRepository) : Controller
    {
        public IActionResult Index()
        {
            var products = productsRepository.GetAll;

            return View(products);
        }
    }
}
