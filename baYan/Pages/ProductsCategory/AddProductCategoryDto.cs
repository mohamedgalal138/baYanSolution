using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.ProductsCategory
{
    public class AddProductCategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="يجب اضافه الاسم")]
        public string? Name { get; set; } 
    }
}
