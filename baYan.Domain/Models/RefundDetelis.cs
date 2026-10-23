namespace baYan.Domain.Models
{
    public class RefundDetelis
    {
        public int Id { get; set; }
        public int RefundId { get; set; }
        public int ProductId { get; set; } 
        public int Quantity { get; set; }
        public double Price { get; set; }


        // Navigation property

        public Refund Refund { get; set; } 
        public Product Product { get; set; } 


    }
}
