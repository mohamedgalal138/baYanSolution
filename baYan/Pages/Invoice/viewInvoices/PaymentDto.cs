namespace baYan.Pages.Invoice.viewInvoices
{
    public class PaymentDto
    {
        public int Id { get; internal set; }
        public DateTime Date { get; internal set; }
        public int Total { get; internal set; }
        public string Type { get; internal set; }
    }
}