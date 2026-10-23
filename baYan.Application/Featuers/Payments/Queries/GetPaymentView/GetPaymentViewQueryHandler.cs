using baYan.Application.Featuers.Payments.DTOs;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Payments.Queries.GetPaymentView
{
    public class GetPaymentViewQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetPaymentViewQuery , PaymentDetailsViewModel?>
    {
        public IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<PaymentDetailsViewModel?> Handle(GetPaymentViewQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Payments.GetAll().Where(e => e.Id == request.Id).Select(e => new PaymentDetailsViewModel()
            {
                Id = e.Id,
                ClientId = e.ClientId,
                Amount = e.Amount,
                ClientName = e.Client.Name,
                Comment = e.Comment,
                Date = e.Date,
                PayMethod = e.PaymentMethod.Name,
                Treasury = e.Treasury.Name
            }).FirstOrDefaultAsync();

            return model;
        }
    }
}
