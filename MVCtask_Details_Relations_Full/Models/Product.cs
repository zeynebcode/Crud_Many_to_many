using Microsoft.AspNetCore.Mvc.ViewEngines;
using MVCtask_Details_Relations_Full.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCtask_Details_Relations_Full.Models
{
    public class Product:BaseEntity
    {
        public string Name {  get; set; }
        public decimal Price {  get; set; }
        public string Description {  get; set; }
        public string SKU {  get; set; }
        public string? ImageUrl {  get; set; }
        [NotMapped]
        public IFormFile ImageFile {  get; set; }
        public List < Category > Categories {  get; set; }
        public List<Tag> Tags {  get; set; }
        public List < Review > Reviews {  get; set; }
    }
}
