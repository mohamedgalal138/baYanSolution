namespace baYan.Domain.DTO
{
    public class RefundViewModel
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public int InvoiceId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public double Total { get; set; }
        public int TotalQuantity { get; set; }
        public List<RefundDetelisesViewModel> Details { get; set; } = new List<RefundDetelisesViewModel>();

    }


    public class RefundDetelisesViewModel
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double Price { get; set; }
    }

}
