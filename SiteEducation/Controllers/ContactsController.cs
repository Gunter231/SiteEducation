using Microsoft.AspNetCore.Mvc;

namespace SiteEducation.Controllers
{
    public class ContactsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
