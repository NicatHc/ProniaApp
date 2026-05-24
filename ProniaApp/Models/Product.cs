using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http; 

namespace ProniaApp.Models
{
    public class Product : BaseEntity
    {
        [Required]
        [StringLength(100), MinLength(2)]
        public string Name { get; set; }

        [StringLength(200), MinLength(3)]
        public string Description { get; set; }

        public string ImageUrl { get; set; } = "uploads/products/no-image.svg";
        [NotMapped]
        public string? SecondaryImageUrl { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
        public decimal Price { get; set; }

        public Category? Category { get; set; }
        public int CategoryId { get; set; }
        [NotMapped] 
        public IFormFile? ImageUpload { get; set; }
    }
}