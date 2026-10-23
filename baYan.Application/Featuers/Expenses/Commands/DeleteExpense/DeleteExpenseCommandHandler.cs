using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Expenses.Commands.DeleteExpense
{
    public class DeleteExpenseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteExpenseCommand , string>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<string> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Expenses.GetByIdAsync(request.Id);
            if (model == null)
            {
                return "حدث خطا لم يتم العثور على هذا المصروف";
            }

            await _unitOfWork.Expenses.Delete(model);

            return "تم حذف المصروف بنجاح";

        }
    }
}
