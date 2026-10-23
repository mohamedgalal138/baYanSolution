using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.TransferBetweenInv.DTO
{
    public class TransferbWarehouseIndexDto
    {
        public int Id { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string FromInventoryName { get; set; } = string.Empty;
        public string ToInventoryName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public bool IsAccepted { get; set; }
    }
}
