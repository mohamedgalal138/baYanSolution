using baYan.Application.Common.Services;
using baYan.Application.Events;
using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using baYan.Domain.Models.ReadModels;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Handlers
{
    public class TreasuryTransActionsEventHandler(IUnitOfWork unitOfWork) : INotificationHandler<TreasuryTransactionCreatedEvent>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;


        public async Task Handle(TreasuryTransactionCreatedEvent notification, CancellationToken cancellationToken)
        {
            var Amounttype = HelperServices.GetTreasuryTransactions(notification.Type , notification.Amount);

            await _unitOfWork.TreasuryTransActions.AddAsync(new TreasuryTransActions
            {
                Credit = Amounttype.Credit,
                Debit = Amounttype.Debit,
                Date = notification.Date,
                RaferanceNo = notification.RaferanceNo,
                PayMethodId = notification.PayMethodId,
                Statment = notification.Statment,
                TreasuryId = notification.TreasuryId,
                RaferanceType = notification.Type

            });

            await _unitOfWork.SaveAsync();

        }


        //public async Task Handle(TransActionsEvent notification, CancellationToken cancellationToken)
        //{
        //    var DebitBalance = await _unitOfWork.ClientTransactions.GetAll()
        //            .Where(e => e.ClientId == notification.ClientId)
        //            .SumAsync(e => (e.Credit ?? 0) - (e.Debit ?? 0) );

        //    if(DebitBalance < 0 )
        //    {

        //        var ClientInvoices = await _unitOfWork.Invoices.GetAll().Where(e => e.ClientId == notification.ClientId)
        //                              .Include(e => e.Payments)
        //                                .Select(e => new
        //                                {
        //                                    id = e.Id,
        //                                    total = e.Total,
        //                                    discount = e.Discount ?? 0,
        //                                    transfer = e.Transfer ?? 0,
        //                                    payment = e.Payments.Sum(e => e.Amount),
        //                                    refund = e.refunds.Sum(e => e.Total)
        //                                })
        //                                .ToListAsync();

        //        var UnpaidInvoice = ClientInvoices
        //            .Where(e => ((e.total + e.transfer) - e.discount) > (e.payment + e.refund)).ToList();

        //        if (UnpaidInvoice.Any())
        //        {
        //            foreach (var invoice in UnpaidInvoice)
        //            {
        //                if (DebitBalance >= 0)
        //                    break;
        //                var remainingAmount = (invoice.total + invoice.transfer - invoice.discount) - invoice.payment + invoice.refund;
        //                if (remainingAmount > 0)
        //                {
        //                    var amountToApply = Math.Min(DebitBalance, remainingAmount);
        //                    //await _unitOfWork.Payments.AddAsync(new Payment
        //                    //    (amountToApply, notification.ClientId, invoice.id, null, 7, 1, true, DateOnly.FromDateTime(DateTime.Today))
        //                    //);

        //                    DebitBalance -= amountToApply;
        //                }
        //            }
        //        }

        //        await _unitOfWork.SaveAsync();
        //    }


        //    await Task.CompletedTask;
        //}

    }
}
