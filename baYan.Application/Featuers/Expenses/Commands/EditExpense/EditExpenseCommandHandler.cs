using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Expenses.Commands.EditExpense
{
    public class EditExpenseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditExpenseCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<int> Handle(EditExpenseCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Expenses.GetByIdAsync(request._model.Id);
            if (model == null)
            {
                throw new Exception("لا يوجد هذا المصروف");
            }

            model.Date = request._model.Date;
            model.Comment = request._model.Description;
            model.ExpenseCategoryId = request._model.CategoryId;
            model.TreasuryId = request._model.TreasuryId;
            model.Amount = request._model.Amount;

            await _unitOfWork.SaveAsync();

            return model.Id;
        }
    }
}
