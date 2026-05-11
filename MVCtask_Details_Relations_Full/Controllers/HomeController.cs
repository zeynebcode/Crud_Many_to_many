using Microsoft.AspNetCore.Mvc;

namespace MVCtask_Details_Relations_Full.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Details(int id)
        {

            return View();
        }
    }
}
