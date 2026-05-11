using MVCtask_Details_Relations_Full.Models.Base;

namespace MVCtask_Details_Relations_Full.Models
{
    public class Review:BaseEntity
    {
       public string Comment {  get; set; }
       public int ProductId {  get; set; }
       public Product Product {  get; set; }
    }
}
