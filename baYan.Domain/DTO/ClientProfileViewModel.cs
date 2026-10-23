namespace baYan.Domain.DTO   
{

    public class ClientProfileViewModel
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public double Balance { get; set; }

        public List<ClientTransactionViewModel> Transactions { get; set; } = new List<ClientTransactionViewModel>();

    }

    public class ClientTransactionViewModel
    {
        public DateTime Date { get; set; }
        public double? Debit { get; set; }
        public double? Credit { get; set; }
        public int? PaymentId { get; set; }
        public int? InvoiceId { get; set; }
        public int? RefundId { get; set; }
        public string Type { get; set; }
    }

}


