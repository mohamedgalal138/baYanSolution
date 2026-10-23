using baYan.Application.Featuers.Products.DTO;
using baYan.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.TransferBetweenInv.DTO
{
    public class AddTransferBInventoriesDto
    {
        public string UserId {  get; set; }
        public int Id { get; set; }
        public LookUpDTO FromInventory { get; set; }
        public LookUpDTO ToInventory { get; set; }
        public LookUpDTO Branch { get; set; }
        public DateTime Date { get; set; }
        public List<TransferItemDto> Products { get; set; } = new List<TransferItemDto>();
    }

    public class TransferItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
