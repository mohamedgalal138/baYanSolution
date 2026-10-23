using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Inventories.DTO
{
    public class GetInventoriesDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Location { get; set; }
        //public int ItemsCount { get; set; }
        //public int TotalQuantity { get; set; }
    }
}
