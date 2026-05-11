using Microsoft.AspNetCore.Mvc;
using MVCtask_Details_Relations_Full.Areas.Admin.ViewModels.Category;
using MVCtask_Details_Relations_Full.Areas.Admin.ViewModels.Tags;
using MVCtask_Details_Relations_Full.DAL;
using MVCtask_Details_Relations_Full.Models;

namespace MVCtask_Details_Relations_Full.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TagsController : Controller
    {
        public readonly AppDbContext _db;
        public TagsController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Tag> tags = await _db.Tags
                .ToListAsync();
            return View(tags);
        }
       
    }
}
