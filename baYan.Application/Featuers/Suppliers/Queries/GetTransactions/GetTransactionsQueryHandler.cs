using baYan.Application.Featuers.Suppliers.Dto;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace baYan.Application.Featuers.Suppliers.Queries.GetTransactions
{
    public class GetTransactionsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetTransactionsQuery, object>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<object> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Suppliers.GetAll().Where(s => s.Id == request.Id)
                        .Select(t => new 
                        {
                            Invoices = t.Purchase.Select(i => new InvoiceDTO
                            {
                                Id = i.Id,
                                Date = i.Date,
                                Total = i.Total,
                                Discount = i.Discount,
                                Type = "Purchase"
                            }).ToList(),
                            Payments = t.SupplierPayments.Select(p => new PaymentDTO
                            {
                                Id = p.Id,
                                Credit = p.Amount,
                                Invoiceid = p.PurchaseId,
                                Date = p.Date,
                                Type = p.PurchaseId != null ? "InvoicePayment" : "Payment",
                            }).ToList(),
                            Refunds = t.Refunds.Select(r => new RefundDTO
                            {
                                Id = r.Id,
                                Invoiceid = r.PurchaseId,
                                Credit = r.Total,
                                Date = r.Date,
                                Type = "Refund"
                            }).ToList()
                        }).FirstOrDefaultAsync();


           var T =  model.Invoices.Select(d=> new TransactionDTO
           {
               id = d.Id,
               date = d.Date,
               Debit = d.Debit,
               Credit = d.Credit,
               type = d.Type,
               invoiceid = d.Id

           })
           .Concat(model.Payments.Select(p=> new TransactionDTO
           {
               id = p.Id,
               date = p.Date,
               Debit = p.Debit,
               Credit =p.Credit,
               type = p.Type,
               invoiceid = p.Invoiceid

           }))
           .Concat(model.Refunds.Select(r=> new TransactionDTO
           {
               id = r.Id,
               date = r.Date,
               Debit = r.Debit,
               Credit = r.Credit,
               type = r.Type,
               invoiceid = r.Invoiceid  

           })).OrderBy(t=> t.date).ToList();


            return T;
                
        }
    }
}
