using System.ComponentModel.DataAnnotations;

namespace baYan.Pages.Products.AddProduct
{
    public class AddProductDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "يجب اضافه اسم المنتج")]
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string? Barcode { get; set; } 

        public int? ReorderLevel { get; set; }


        [Required(ErrorMessage = "للمنتج يجب اختيار  التصنيف الرئيسى")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "يجب اختيار التصنيف الفرعي للمنتج")]
        public int SubcategoryId { get; set; }

        public bool IsActive { get; set; } = true;                    


        [Required(ErrorMessage = "يجب اضافه سعر المنتج")]
        public decimal Price { get; set; }


    }
}
