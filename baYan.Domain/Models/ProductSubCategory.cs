using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class ProductSubCategory
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NormlizedName { get; set; } = string.Empty;

        public List<Product> Products { get; set; }
        public ProductCategory Categories { get; set; }
    }
}
