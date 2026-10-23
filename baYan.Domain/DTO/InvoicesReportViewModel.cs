namespace baYan.Domain.DTO
{
    public class InvoicesReportViewModel
    {
        public int InvoiceId { get; set; }
        public string Date { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public double Total { get; set; }
        public double PaidAmount { get; set; }
        public double Outstanding { get; set; }
        public double TotalRefund { get; set; }

    }
}
