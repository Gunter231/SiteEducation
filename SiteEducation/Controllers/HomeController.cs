using System.Diagnostics;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using SiteEducation.Models;
using SiteEducation.Repositories;

namespace SiteEducation.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var products = ProductsRepository.GetAll;

            return View(products);
        }
    }
}
