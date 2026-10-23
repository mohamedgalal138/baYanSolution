using baYan.Domain.DTO;

namespace baYan.Application.Featuers.Clients.DTO
{
    public class AddClientDto
    {
        public int? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int AccountId { get; set; }
        public string? Address { get; set; }
        public double? CreditLimte { get; set; }
        public bool IsActive { get; set; } = true;

        public List<PhoneNoDto> phoneNos { get; set; } = new();
    }
}
