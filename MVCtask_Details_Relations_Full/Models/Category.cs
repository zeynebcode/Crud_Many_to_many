using MVCtask_Details_Relations_Full.Models.Base;

namespace MVCtask_Details_Relations_Full.Models
{
    public class Category:BaseEntity
    {
        public string Name {  get; set; }
        public List <Product>? Products {  get; set; }
    }
}
