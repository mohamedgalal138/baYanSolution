using baYan.Pages.Invoice.AddInvoices;
using baYan.ViewModel;
using System.ComponentModel.DataAnnotations;


namespace baYan.Pages.Inventory.TransferbetweenInv
{
    public class TransferbtweenInvDto
    {
        public string UserId { get; set; } = "12345678910";
        public int Id {  get; set; }

        [Required(ErrorMessage = "يجب اختيار التاريخ")]
        public DateTime? Date { get; set; } = DateTime.Now;
        public string? Comment { get; set; }

        [Required(ErrorMessage = "يجب اختيار المخزن")]
        public LookUpDTO FromInventory { get; set; } = new();

        [Required(ErrorMessage = "يجب اختيار المخزن المحول اليه")]
        public LookUpDTO ToInventory { get; set; } = new();

        [Required(ErrorMessage = "يجب اختيار الفرع")]
        public LookUpDTO Branch { get; set; } = new();


        [MinLength(1, ErrorMessage = "يجب اختيار منتج واحد على الاقل")]
        public List<TransferbtweenInvDtoRow> Products { get; set; } = new();

    }

    public class TransferbtweenInvDtoRow
    {
        public int Id { get; set; }

        [Range(1 , int.MaxValue , ErrorMessage ="يجب اختيار المنتج قبل الحفظ")]
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public ProductsDto? SelectedProduct { get; set; } = new(); 

    }
}
