using Microsoft.AspNetCore.Mvc;

namespace MVCDemo03.Controllers
{
    public class TrainerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
