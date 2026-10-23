using baYan.Domain.Interfaces;

namespace baYan.Domain.Models;

public class Payment : BaseEntity , IBaseEntity
{ 
    public int Id { get; set; }
    public string UserId { get ; set ; }
    public int BranchId { get; set; }
    public  DateTime Date { get ; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool isAudit { get; set ; }
    public double Amount { get; set; }
    public string? Comment { get; set; }
    public string? ImageUrl { get; set; }
    public int ClientId { get; set; }
    public int? InvoiceId { get; set; }
    public int TreasuryId { get; set; }
    public int PaymentMethodId { get; set; }
    public bool bySystem { get; set; } = false;


    public AppUser AppUsers { get; set; } 
    public Branch Branch {  get; set; }
    public Client Client { get; set; } 
    public Treasury Treasury { get; set; } 
    public PaymentMethod PaymentMethod { get; set; } 
    public Invoice? Invoice { get; set; }

}
