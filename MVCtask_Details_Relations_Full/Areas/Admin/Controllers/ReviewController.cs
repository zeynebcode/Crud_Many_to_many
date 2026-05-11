using Microsoft.AspNetCore.Mvc;

namespace MVCtask_Details_Relations_Full.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReviewController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
