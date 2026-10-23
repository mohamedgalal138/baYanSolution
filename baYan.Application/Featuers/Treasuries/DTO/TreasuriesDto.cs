using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasuries.DTO
{
    public class TreasuriesDto
    {
        public int Id {  get; set; }
        public required string Name { get; set; }
        public double Balance { get; set; }

    }
}
