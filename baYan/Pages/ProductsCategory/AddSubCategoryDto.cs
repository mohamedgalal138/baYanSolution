using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.ProductsCategory
{
    public class AddSubCategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="يجب ادخال اسم القسم الفرعي")]
        public string Name { get; set; } = string.Empty;
        public int CategoryId {  get; set; }
    }
}
