 using Microsoft.AspNetCore.Mvc;
using SiteEducation.Models;

namespace SiteEducation.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Authorization()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Authorization(Authorization authorization)
        { 
            return View();
        }
    }
}
