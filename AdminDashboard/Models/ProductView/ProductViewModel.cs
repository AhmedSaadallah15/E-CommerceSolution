using E_Commerce.Domain.Entities.ProductModule;
using System.ComponentModel.DataAnnotations;

namespace AdminDashboard.Models.ProductView
{
    public class ProductViewModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage ="Prodcut Name Is Required")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Description Is Required")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Price Is Required")]
        [Range(1,100000)]
        public decimal Price { get; set; } = default!;

        public int BrandId { get; set; } = default!;
        public ProductBrand? Brand { get; set; } = default!;
        public int TypeId { get; set; } = default!;
        public ProductType? Type { get; set; } = default!;

        public IFormFile Image { get; set; } = default!;
        public string? PictureUrl { get; set; } = default!;

    }
}
