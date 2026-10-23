using baYan.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.POS.DTO
{
    public class AddPosDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public LookUpDTO Branch {  get; set; }
        public LookUpDTO Inventory {  get; set; }
        public LookUpDTO Treasury { get; set; }

        public double? Discount { get; set; }
        public double? Transfer { get; set; }
        public double Total { get; set; }
        public string? Comment { get; set; }

        public List<PosProductsDto> Items { get; set; } = new();
        public List<PosPaymentsDto> Payments { get; set; } = new();


    }

    public class PosProductsDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; } 
        public int? Discount { get; set; }

    }

    public class PosPaymentsDto
    {
        public int Id { get; set; }
        public double Amount { get; set; }
        public LookUpDTO PayMethod { get; set; } = new();
        public string? Comment { get; set; }

    }
}
