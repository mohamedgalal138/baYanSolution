using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace baYan.Application.Featuers.Payments.Queries.SetUpPayment
{
    public class SetUpPaymentQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<SetUpPaymentQuery, AddPaymentViewModel>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<AddPaymentViewModel> Handle(SetUpPaymentQuery request, CancellationToken cancellationToken)
        {
            var model = new AddPaymentViewModel()
            {
                ClientId = request.ClientId,
                Date = DateTime.Now,
                InvoiceId = request.InvoiceId,
            };

            if (request.InvoiceId!= null)
            {
                model.InvoiceId = request.InvoiceId;
                model.InvoiceTotal = await _unitOfWork.Invoices.GetAll().Where(i => i.Id == request.InvoiceId)
                        .SumAsync(e =>( e.Total - (e.Discount ?? 0) + (e.Transfer ?? 0)) - e.Payments.Sum(p=> p.Amount));
                model.Amount = model.InvoiceTotal ?? 0;
            }


            return model;
        }
    }
}
