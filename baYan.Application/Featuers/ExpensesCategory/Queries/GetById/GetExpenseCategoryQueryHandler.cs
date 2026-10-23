using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ExpensesCategory.Queries.GetById
{
    public class GetExpenseCategoryQueryHandler : IRequestHandler<GetExpenseCategoryQuery, ExpenseCategory>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetExpenseCategoryQueryHandler( IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;   
        }
        public async Task<ExpenseCategory> Handle(GetExpenseCategoryQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.ExpenseCategories.GetByIdAsync(request.Id);

            return model;

        }
    }
}
