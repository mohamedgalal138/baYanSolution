using baYan.Application.Featuers.JournalEntries.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.JournalEntries.Queries.GetJournalbyId
{
    public class GetJournalByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetJournalByIdQuery, ViewJournalEntry?>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ViewJournalEntry?> Handle(GetJournalByIdQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.JournalEntry.GetAll().Where(e => e.Id == request.id)
                    .Select( e => new ViewJournalEntry()
                    {
                        Id = e.Id,
                        Description = e.Description,
                        Date = e.Date,
                        CreditAccounts =  e.Details.Where(e=> e.Credit != null).OrderBy(e=> e.Id).Select(e => new JournalEntryRowViewDto()
                        {
                            Id = e.Id,
                            AccountId = e.AccountId,
                            AccountName = e.Account.Name,
                            AccountCode = e.Account.Code,
                            JoournalId = e.JournalId,
                            Amount = e.Credit ?? 0
                        }).ToList(),
                        DebitAccounts = e.Details.Where(e => e.Debit != null).OrderBy(e => e.Id).Select(e => new JournalEntryRowViewDto()
                        {
                            Id = e.Id,
                            AccountId = e.AccountId,
                            AccountName = e.Account.Name,
                            AccountCode = e.Account.Code,
                            JoournalId = e.JournalId,
                            Amount = e.Debit ?? 0
                        }).ToList()

                    }).FirstOrDefaultAsync();


            return model;
        }
    }
}
