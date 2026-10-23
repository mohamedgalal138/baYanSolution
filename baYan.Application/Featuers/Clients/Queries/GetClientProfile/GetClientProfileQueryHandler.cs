using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Featuers.Clients.Queries.GetClientProfile
{
    public class GetClientProfileQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetClientProfileQuery, Profile?>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        

        public async Task<Profile?> Handle(GetClientProfileQuery request, CancellationToken cancellationToken)
        {

            var Client = await _unitOfWork.Clients.GetAll().Where(e => e.Id == request.Id)
                .Select(c => new Profile()
                {
                    Id = c.Id,
                    Name = c.Name,
                    Code = c.Code,
                    InvoiceCount = c.Invoices.Count(),
                    PaymentCount = c.payments.Where(e=> !e.bySystem).Count(),
                    RefundCount = c.Refunds.Count(),
                    InvoiceAmount = c.Invoices.Sum(e => e.Total - (e.Discount ?? 0) + (e.Transfer ?? 0)),
                    PaymentAmount = c.payments.Where(e=> !e.bySystem).Sum(e => e.Amount),
                    RefundAmount = c.Refunds.Sum(x=> x.Total),
                    OutStanding = c.Invoices.Sum(e => e.Total - (e.Discount ?? 0) + (e.Transfer ?? 0)) - 
                    (c.payments.Where(e => !e.bySystem).Sum(e => e.Amount) + c.Refunds.Sum(x => x.Total))

                }).FirstOrDefaultAsync();

            return Client;


        }
    }
}
