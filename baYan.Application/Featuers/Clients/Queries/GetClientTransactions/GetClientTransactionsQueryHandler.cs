using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Queries.GetClientTransactions
{
    public class GetClientTransactionsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetClientTransactionsQuery, object>
    {
        private readonly IUnitOfWork _unitofwork = unitOfWork;

        public async Task<object> Handle(GetClientTransactionsQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitofwork.Clients.GetAll().Where(e => e.Id == request.Id)
                        .Select(e => new
                        {
                            invoice = e.Invoices.Select(i => new
                            {
                                invoiceId = i.Id,
                                date = i.Date,
                                credit = i.Total - (i.Discount ?? 0) + ( i.Transfer ?? 0),
                                debit = 0,
                                type = "invoice",
                                paymentid = 0,
                                refundid = 0
                            }).ToList(),

                            payment = e.payments.Where(e=> e.InvoiceId == null).Select(p=> new
                            {
                                paymentid = p.Id,
                                date = p.Date,
                                debit = p.Amount,
                                credit = 0,
                                type = "payment",
                                invoiceid = 0,
                                refundid = 0
                            }).ToList(),

                            refund = e.Refunds.Select(r=> new
                            {
                                refundid = r.Id,
                                date = r.Date,
                                debit = r.Total,
                                credit = 0,
                                type = "refund",
                                paymentid = 0,
                                invoiceid = r.InvoiceId
                            }).ToList(),

                            invoicepayment = e.payments.Where(e=> e.InvoiceId != null && !e.bySystem).Select(i=> new
                            {
                                paymentid = i.Id,
                                invoiceid = i.InvoiceId,
                                refundid = 0,
                                date = i.Date,
                                debit = i.Amount,
                                credit = 0,
                                type = "invoicepayment"

                            }).ToList()

                        }).FirstOrDefaultAsync();

            if(model == null)
            {
                return "لا يوجد حركات لهذا العميل";
            }


            var data = model.invoice.Select(e=> new ClientTransactionViewModel
            {
                InvoiceId = e.invoiceId,
                Credit = e.credit,
                Date = e.date,
                Debit = e.debit,
                PaymentId = e.paymentid,
                RefundId = e.refundid,
                Type = e.type,
            })
                .Concat(model.payment.Select(e=> new ClientTransactionViewModel
            {
                PaymentId = e.paymentid,
                Credit=e.credit,
                Date = e.date,
                Debit = e.debit,
                InvoiceId = e.invoiceid,
                RefundId=e.refundid,
                Type = e.type
            }))
                .Concat(model.invoicepayment.Select(e=> new ClientTransactionViewModel
            {
                InvoiceId=e.invoiceid,
                PaymentId = e.paymentid,
                Credit = e.credit,
                Date = e.date,
                Debit=e.debit,
                RefundId=e.refundid,
                Type = e.type
            }))
                .Concat(model.refund.Select(e=> new ClientTransactionViewModel
            {
                RefundId=e.refundid,
                Type = e.type,
                Credit = e.credit,
                Date = e.date,
                Debit = e.debit,
                InvoiceId=e.invoiceid,
                PaymentId = e.paymentid

            }))
                .OrderBy(e=> e.Date).ToList();




            return data;
        }
    }
}
