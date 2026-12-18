using Microsoft.AspNetCore.Mvc;
using MVCDemo03.Models;
using MVCDemo03.Repositories.Interfeses;
using System.Diagnostics;

namespace MVCDemo03.Controllers
{
    
    public class HomeController : Controller
    {
        private readonly IAnalyticalServicess analytical;

        public HomeController(IAnalyticalServicess analytical)
                {
            this.analytical = analytical;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await analytical.analyticsView(ct);
            return View(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
