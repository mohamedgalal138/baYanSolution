using baYan.Components.Layout.Tabs;
using baYan.IServices.Suppliers;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Supplier.AddSupplier
{
    public class AddSupplierDto : ComponentBase
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public List<SupplierPhonsDto> SupplierPhonsDtos { get; set; } = [];


    }
    public class SupplierPhonsDto
    {
        public string Number { get; set; } = string.Empty;

    }
}
