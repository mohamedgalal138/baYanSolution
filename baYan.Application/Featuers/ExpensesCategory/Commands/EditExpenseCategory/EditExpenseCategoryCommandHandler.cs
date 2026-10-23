using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ExpensesCategory.Commands.EditExpenseCategory
{
    public class EditExpenseCategoryCommandHandler : IRequestHandler<EditExpenseCategoryCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EditExpenseCategoryCommandHandler( IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task Handle(EditExpenseCategoryCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.ExpenseCategories.GetByIdAsync(request.model.Id);

            if(model != null)
            {
                model.Name = request.model.Name;
            }

            await _unitOfWork.SaveAsync();


        }
    }
}
