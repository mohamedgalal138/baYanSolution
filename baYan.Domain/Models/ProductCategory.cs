using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class ProductCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NormlizedName { get; set; } = string.Empty;


        public List<Product> Products { get; set; }
        public List<ProductSubCategory> SubCategories { get; set; }
    }
}
