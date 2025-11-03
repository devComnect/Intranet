using Microsoft.AspNetCore.Mvc;

namespace Projeto.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
