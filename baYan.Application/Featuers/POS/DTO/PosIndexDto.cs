using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.POS.DTO
{
    public class PosIndexDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string InventoryName { get; set; } = string.Empty;
        public string TreasuryName { get; set; } = string.Empty;
        public double Total { get; set; }
    }
}
