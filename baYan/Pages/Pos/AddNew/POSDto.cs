using baYan.ViewModel;
using System.ComponentModel.DataAnnotations;


namespace baYan.Pages.Pos.AddNew
{
    public class POSDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; } = 1;
        public string ClientName { get; set; } = string.Empty;
        public string UserId { get; set; } = "12345678910";

        [Required(ErrorMessage = "يجب اختيار الفرع")]
        public LookUpDTO? Branch { get; set; } = null;

        [Required(ErrorMessage = "يجب اختيار المخزن")]
        public LookUpDTO? Inventory { get; set; } = null;

        [Required(ErrorMessage = "يجب اختيار الخزينه")]
        public LookUpDTO? Treasury { get; set; } = null;

        public double? Discount { get; set; }
        public double? Transfer { get; set; }
        public double Total { get; set; }
        public string? Comment { get; set; }

        public List<PosCartItemDto> Items { get; set; } = new();

        public List<PosPaymentsDto> Payments { get; set; } = new();

    }

    public class PosCartItemDto
    {
        public int ProductId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 1;
        public int Discount { get; set; }
        public decimal Total =>( Price + Discount ) * Quantity;
    }

    public class PosPaymentsDto
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public double Amount { get; set; }
        public LookUpDTO PayMethod { get; set; } = new();
        public string? Comment { get; set; }

    }

}
