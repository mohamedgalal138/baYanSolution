using baYan.Application.Featuers.Expenses.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Expenses.Queries.GetById
{
    public class GetExpenseByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetExpenseByIdQuery , ExpensesDto>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ExpensesDto> Handle(GetExpenseByIdQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Expenses.GetAll().Where(e => e.Id == request.Id)
                                        .Select(e => new ExpensesDto
                                        {
                                           Id = e.Id,
                                           Amount = e.Amount,
                                           Date = e.Date,
                                           Description = e.Comment,
                                           CategoryName = e.category.Name,
                                           TreasuryName = e.Treasury.Name,
                                           CategoryId = e.ExpenseCategoryId,
                                           TreasuryId = e.TreasuryId

                                        }).FirstOrDefaultAsync();

            if(model == null)
            {
                throw new Exception("حدث خطا ما لا يوجد مصروف بهذا الرقم ");
            }

            return model;
        }
    }
}
