using baYan.Application.Featuers.SupplierPayment.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SupplierPayment.Queries.GetPaymentToEdit
{
    public class GetToEditQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetToEditQuery, AddSupplierPaymentDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<AddSupplierPaymentDTO> Handle(GetToEditQuery request, CancellationToken cancellationToken)
        {
            var model =  await _unitOfWork.SuppliersPayments.GetAll().Where(e => e.Id == request.Id)
                .Include(e=> e.Treasury).Include(e=> e.PaymentMethod)
                .Select( p => new AddSupplierPaymentDTO
                {
                    Id = p.Id,
                    InvoiceId = p.PurchaseId,
                    SupplierId = p.SupplierId,
                    SupplierName = p.Supplier.Name,
                    Amount = p.Amount,
                    Date = p.Date,
                    Comment = p.Comment,
                    Treasury = new LookUpDTO { Id =p.TreasureId , Name = p.Treasury.Name },
                    PayMethod = new LookUpDTO { Id=p.PayMethodId , Name = p.PaymentMethod.Name}
                }).FirstOrDefaultAsync();

            if (model == null)
            {
                throw new Exception("لا يوجد دفعة بهذا الرقم");
            }


            return model;
        }
    }
}
