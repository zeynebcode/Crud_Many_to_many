using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCtask_Details_Relations_Full.Areas.Admin.ViewModels.Category;
using MVCtask_Details_Relations_Full.DAL;
using MVCtask_Details_Relations_Full.Models;

namespace MVCtask_Details_Relations_Full.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        public readonly AppDbContext _db;
        public CategoryController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Category> categories = await _db.Categories
                //.Include(c=>c.Products)
                .ToListAsync();
            return View(categories);
        }
        public async Task<IActionResult> Add()
        {
            ViewBag.Products=await _db.Products.ToListAsync(); 
            return View();  
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddCategoryVM categoryVM)
        {
            Category category = new Category
            { Id = categoryVM.Id,
                Name = categoryVM.Name

            };
            //if(categoryVM.ProductIds!=null)
            //{
            //    category.Products = await _db.Products
            //       .Where(c => categoryVM.ProductIds
            //       .Contains(c.Id))
            //       .ToListAsync();
            //}
            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));  
        }

        public async Task<IActionResult>Delete(int id)
        {

            Category category = await _db.Categories.FindAsync(id);
            category.IsDeleted = true;
            await _db.SaveChangesAsync(); 
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Restore(int id)
        {

            Category category = await _db.Categories.FindAsync(id);
            category.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            Category category = await _db.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            UpdatetagsVM vm = new UpdatetagsVM
            {
                Id = category.Id,
                Name = category.Name
            };

            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult>Update(UpdatetagsVM categoryVM)
        {
            Category oldcategory = await _db.Categories.FindAsync(categoryVM.Id);
            if (oldcategory == null)
            {
                return NotFound();  
            }
                oldcategory.Id = categoryVM.Id; 
                oldcategory.Name = categoryVM.Name;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
