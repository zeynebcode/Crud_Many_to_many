using Microsoft.EntityFrameworkCore;
using MVCtask_Details_Relations_Full.Models;

namespace MVCtask_Details_Relations_Full.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }    
        public DbSet<Product> Products {  get; set; }  
        public DbSet<Category> Categories { get; set; }
        public DbSet<Tag> Tags { get; set; }    
        public DbSet<Review> Reviews { get; set; }

        internal async Task<List<Tag>> Tags()
        {
            throw new NotImplementedException();
        }
    }
}
