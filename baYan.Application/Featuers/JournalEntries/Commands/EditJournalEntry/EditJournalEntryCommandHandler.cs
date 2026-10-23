using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using baYan.Domain.Models.ReadModels;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.JournalEntries.Commands.EditJournalEntry
{
    public class EditJournalEntryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditJournalEntryCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<int> Handle(EditJournalEntryCommand request, CancellationToken cancellationToken)
        {
            var entry = await _unitOfWork.JournalEntry.GetByIdAsync(request._model.Id);
            if(entry == null)
                throw new Exception("Journal Entry Not Found");

            entry.Date = request._model.Date;
            entry.Description = request._model.Description;


            var accounts = await _unitOfWork.JournalEntryDetails.GetAll().Where(e => e.JournalId == entry.Id).ToListAsync();

            var Ledger = await _unitOfWork.LedgerAccounts.GetAll().Where(e => e.JounralEntryId == entry.Id).ToListAsync();

            var Accountdeleted = accounts.Where(a => !request._model.CreditAccounts.Any(e => e.Id == a.Id)
                                          && !request._model.DebitAccounts.Any(e => e.Id == a.Id)).ToList();

            var LedgerDeleted = Ledger.Where(l => !request._model.CreditAccounts.Any(e => e.AccountId == l.AccountId)
                                            && !request._model.DebitAccounts.Any(e => e.AccountId == l.AccountId)).ToList();

            var ledgerAccounts = Ledger.ToDictionary(e => e.AccountId);

            foreach (var account in Accountdeleted)
            {
                await _unitOfWork.JournalEntryDetails.Delete(account);

            }

            foreach(var L in LedgerDeleted)
            {
                await _unitOfWork.LedgerAccounts.Delete(L);
            }

            var map = accounts.ToDictionary(e => e.Id);

            foreach (var credit in request._model.CreditAccounts)
            {
                if(credit .Id != 0 && map.TryGetValue(credit.Id  , out var c) && ledgerAccounts.TryGetValue(credit.AccountId , out var L))
                {
                    c.AccountId = credit.AccountId;
                    c.Credit = (double?)credit.Amount;
                    L.Credit = (double?)credit.Amount;
                    L.Date = DateTime.Parse(request._model.Date.ToString());
                    L.Statment = request._model.Description;
                    L.AccountId = credit.AccountId;
                }   
                else
                {
                    await _unitOfWork.JournalEntryDetails.AddAsync(new JournalEntryDetails
                    {
                        JournalId = entry.Id,
                        AccountId = credit.AccountId,
                        Credit = (double?)credit.Amount,
                    });
                    await _unitOfWork.LedgerAccounts.AddAsync(new LedgerAccount
                    {
                        JounralEntryId = entry.Id,
                        AccountId = credit.AccountId,
                        Date = DateTime.Parse(request._model.Date.ToString()),
                        Credit = (double?)credit.Amount,
                        Statment = request._model.Description,
                    });
                }
            }

            foreach(var debit in request._model.DebitAccounts)
            {
                if(debit .Id != 0 && map.TryGetValue(debit.Id , out var d) && ledgerAccounts.TryGetValue(debit.AccountId, out var L))
                {
                    d.AccountId = debit.AccountId;
                    d.Debit = (double?)debit.Amount;

                    L.Debit = (double?)debit.Amount;
                    L.Date = DateTime.Parse(request._model.Date.ToString());
                    L.Statment = request._model.Description;
                    L.AccountId = debit.AccountId;
                }
                else
                {
                    await _unitOfWork.JournalEntryDetails.AddAsync(new JournalEntryDetails
                    {
                        JournalId = entry.Id,
                        AccountId = debit.AccountId,
                        Debit = (double?)debit.Amount,
                    });
                    await _unitOfWork.LedgerAccounts.AddAsync(new LedgerAccount
                    {
                        JounralEntryId = entry.Id,
                        AccountId = debit.AccountId,
                        Date = DateTime.Parse(request._model.Date.ToString()),
                        Debit = (double?)debit.Amount,
                        Statment = request._model.Description,
                    });
                }
            }

            await _unitOfWork.SaveAsync();

            return entry.Id;


        }
    }
}
