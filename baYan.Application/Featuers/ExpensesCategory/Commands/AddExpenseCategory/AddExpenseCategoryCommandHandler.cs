using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ExpensesCategory.Commands.AddExpenseCategory
{
    public class AddExpenseCategoryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddExpenseCategoryCommand>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        
        public async Task Handle(AddExpenseCategoryCommand request, CancellationToken cancellationToken)
        {
            var model = new ExpenseCategory
            {
                Name = request.model.Name
            };

            await _unitOfWork.ExpenseCategories.AddAsync(model);
            await _unitOfWork.SaveAsync();
            
        }
    }
}
