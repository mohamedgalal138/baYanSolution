using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using baYan.Domain.Models.ReadModels;
using MediatR;

namespace baYan.Application.Featuers.JournalEntries.Commands.AddJournalEntry
{
    public class AddJournalEntryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddJournalEntryCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<int> Handle(AddJournalEntryCommand request, CancellationToken cancellationToken)
        {
            var JournalModel = new JournalEntry()
            {
                Date = request._model.Date,
                Description = request._model.Description,
                UserId = "12345678910"

            };

            await _unitOfWork.JournalEntry.AddAsync(JournalModel);

            await _unitOfWork.SaveAsync();

            if(request._model.DebitAccounts == null)
                    throw new Exception("Debit Accounts cannot be null");
            
            if(request._model.CreditAccounts == null)
                     throw new Exception("Credit Accounts cannot be null");

            foreach (var credit in request._model.CreditAccounts)
            {

                await _unitOfWork.JournalEntryDetails.AddAsync(new JournalEntryDetails
                {
                    AccountId = credit.AccountId,
                    JournalId = JournalModel.Id,
                    Credit = (double?)credit.Amount,
                });

                await _unitOfWork.LedgerAccounts.AddAsync(new LedgerAccount
                {
                    JounralEntryId = JournalModel.Id,
                    AccountId = credit.AccountId,
                    Date = DateTime.Parse(request._model.Date.ToString()),
                    Credit = (double?)credit.Amount,
                    Statment = request._model.Description,
                });
            }


            foreach (var debit in request._model.DebitAccounts)
            {
                await _unitOfWork.JournalEntryDetails.AddAsync(new JournalEntryDetails
                {
                    AccountId = debit.AccountId,
                    JournalId = JournalModel.Id,
                    Debit = (double?)debit.Amount,
                });

                await _unitOfWork.LedgerAccounts.AddAsync(new LedgerAccount
                {
                    JounralEntryId = JournalModel.Id,
                    AccountId = debit.AccountId,
                    Date = DateTime.Parse(request._model.Date.ToString()),
                    Debit = (double?)debit.Amount,
                    Statment = request._model.Description,
                });
            }

            await _unitOfWork.SaveAsync();

            return JournalModel.Id;

        }
    }
}
