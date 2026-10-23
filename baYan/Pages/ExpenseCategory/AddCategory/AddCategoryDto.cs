using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.ExpenseCategory.AddCategory
{
    public class AddCategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="يجب اضافه اسم التصنيف")]
        public string Name { get; set; } = string.Empty;

    }
}
