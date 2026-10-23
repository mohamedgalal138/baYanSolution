using baYan.Pages.Invoice.AddInvoices;

namespace baYan.Pages.Invoice.viewInvoices
{
    public class InvoiceViewDto
    {
        public int InvoiceId { get; set; }

        public int ClientId { get; set; }

        public string? ClientName { get; set; }

        public DateTime Date { get; set; }

        public decimal Total { get; set; }

        public decimal TotalOver {  get; set; }

        public decimal? Discount { get; set; }

        public decimal? Transfer { get; set; }

        public decimal? Outstanding {  get; set; }

        public int TotalQuantity {  get; set; }

        public decimal? PaidAmount { get; set; }

        public decimal? RefundAmount { get; set; }

        public List<InvoiceProductViewModel> Products { get; set; } = new List<InvoiceProductViewModel>();

    }


    public class InvoiceProductViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public ProductsDto? SelectedProduct { get; set; }
    }
}

