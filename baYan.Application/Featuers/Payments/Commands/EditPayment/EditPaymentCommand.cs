using baYan.Domain.DTO;
using baYan.Domain.Models;
using MediatR;


namespace baYan.Application.Featuers.Payments.Commands.EditPayment
{
    public record EditPaymentCommand(AddPaymentViewModel model) : IRequest<int>;
}
