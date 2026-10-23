using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Featuers.Suppliers.Queries.GetInvoices
{
    public class GetInvoicesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetInvoicesQuery , object>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<object> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
        {
            var invoices = await _unitOfWork.Purchases.GetAll().Where(e => e.SupplierId == request.Id)
                            .OrderByDescending(e=> e.Date)
                            .Select(e => new { 
                            
                                Date = e.Date,
                                Id = e.Id,
                                Total = ((e.Total) - (e.Discount ?? 0)),
                                OutStanding = ( e.Total  - (e.Discount ?? 0)) - e.SuppliersPayments.Sum(d=> d.Amount)

                            }).ToListAsync();

            return invoices;
        }
    }
}
