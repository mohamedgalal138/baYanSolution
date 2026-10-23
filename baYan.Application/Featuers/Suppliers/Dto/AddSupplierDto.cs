using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Dto
{
    public class AddSupplierDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public List<SupplierPhonsDto> SupplierPhonsDtos {  get; set; }

    }
    public class SupplierPhonsDto
    {
      public  string Number { get; set; } = string.Empty;

    }
}
