using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Authentication_With_JWT.Models.EcomModels
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string? ProductCode { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;



        [Required(ErrorMessage = "Category is required.")]
        [StringLength(50, ErrorMessage = "Category must be at most 50 characters.")]
        public string Category { get; set; } = string.Empty;



        public string? ImagePath { get; set; } = string.Empty;

        [NotMapped]
        [JsonIgnore]
        public IFormFile ImageCoverFile { get; set; }




        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }



        [Required(ErrorMessage = "Minimum quantity is required.")]
        [Range(1, 10000, ErrorMessage = "Minimum quantity must be at least 1.")]
        public int MinimumQuantity { get; set; }



        [Range(0, 100, ErrorMessage = "Discount rate must be between 0 and 100.")]
        public double DiscountRate { get; set; }

    }
}
