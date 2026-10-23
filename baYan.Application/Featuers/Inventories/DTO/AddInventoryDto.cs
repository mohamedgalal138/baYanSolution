using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Inventories.DTO
{
    public class AddInventoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="يجب ادخال اسم المخزن")]
        public string Name { get; set; }
        public string? Location { get; set; }
    }
}
