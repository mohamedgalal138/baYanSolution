using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace baYan.Application.Featuers.ExpensesCategory.Queries.GetAll
{
    public class GetAllExpenseCategoryQueryHandler : IRequestHandler<GetAllExpenseCategoryQuery , IEnumerable<Domain.Models.ExpenseCategory>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllExpenseCategoryQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public  async Task<IEnumerable<Domain.Models.ExpenseCategory>> Handle(GetAllExpenseCategoryQuery request, CancellationToken cancellationToken)
        {
            var models = await _unitOfWork.ExpenseCategories.GetAll().ToListAsync();

            return  models;
            
        }
    }
}
