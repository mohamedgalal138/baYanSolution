using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Inventory.InventoryIndex
{
    public class InventoriesIndexDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="يجب اضافه اسم المخزن")]
        public string Name { get; set; } 
        public string? Location { get; set; }
    }
}
