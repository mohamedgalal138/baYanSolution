using baYan.Application.Featuers.SupplierPayment.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Featuers.SupplierPayment.Queries.GetById
{
    public class GetSupplierPaymentQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetSupplierPaymentQuery , AddSupplierPaymentDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<AddSupplierPaymentDTO> Handle(GetSupplierPaymentQuery request, CancellationToken cancellationToken)
        {
            var model =  await _unitOfWork.SuppliersPayments.GetAll().Where(e => e.Id == request.Id)
                                    .Select(p => new AddSupplierPaymentDTO
                                    {
                                        Id = p.Id,
                                        Amount = p.Amount,
                                        Comment = p.Comment,
                                        SupplierId = p.SupplierId,
                                        Date = p.Date,
                                        SupplierName = p.Supplier.Name,
                                        InvoiceId = p.PurchaseId,
                                        PayMethod = new LookUpDTO {Id = p.PayMethodId , Name = p.PaymentMethod.Name },
                                        Treasury = new LookUpDTO { Id = p.TreasureId , Name = p.Treasury.Name}
                                    }).FirstOrDefaultAsync();

            if (model == null)
            {
                throw new Exception("حدث خطا ما \n لا يوجد عمليه دفع بهذا الرقم ....");
            }
            return model;
        }
    }
}
