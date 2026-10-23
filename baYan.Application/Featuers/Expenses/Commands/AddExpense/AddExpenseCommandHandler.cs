using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;


namespace baYan.Application.Featuers.Expenses.Commands.AddExpense
{
    public class AddExpenseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddExpenseCommand , int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<int> Handle(AddExpenseCommand request, CancellationToken cancellationToken)
        {
            var model = new Expense
            {
                Amount = request._model.Amount,
                Date = request._model.Date,
                Comment = request._model.Description,
                ExpenseCategoryId = request._model.CategoryId,
                TreasuryId = request._model.TreasuryId,
            };

            await _unitOfWork.Expenses.AddAsync(model);

            await _unitOfWork.SaveAsync();

            return model.Id;
        }
    }
}
