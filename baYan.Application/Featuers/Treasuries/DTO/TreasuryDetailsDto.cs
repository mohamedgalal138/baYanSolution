using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasuries.DTO
{
    public class TreasuryDetailsDto
    {
        public int Id { get; set; }
        public List<Details> details {  get; set; }

    }

    public class Details
    {
        public int RefId { get; set; }
        public string RefName { get; set; }
        public DateTime date { get; set; }
        public string? Description { get; set; }
        public double? Credit { get; set; }
        public double? Debit { get; set; }
        public string Type { get; set; }
    }

}
