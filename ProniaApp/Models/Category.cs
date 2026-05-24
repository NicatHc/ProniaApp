using System.ComponentModel.DataAnnotations;

namespace ProniaApp.Models
{
    public class Category : BaseEntity
    {
        [Required] 
        [StringLength(100), MinLength(2)]
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}