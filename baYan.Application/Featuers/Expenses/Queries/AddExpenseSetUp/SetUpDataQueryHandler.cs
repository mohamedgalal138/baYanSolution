using baYan.Application.Featuers.Expenses.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Expenses.Queries.AddExpenseSetUp
{
    public class SetUpDataQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<SetUpDataQuery , AddExpenseDto>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<AddExpenseDto> Handle(SetUpDataQuery request, CancellationToken cancellationToken)
        {
            var Category = await _unitOfWork.ExpenseCategories.GetAll().Select(c => new LookUpDTO
            {
                Id = c.Id,
                Name = c.Name

            }).ToListAsync();

            var Treasury = await _unitOfWork.Treasuries.GetAll().Select(t => new LookUpDTO
            {
                Id = t.Id,
                Name = t.Name,

            }).ToListAsync();

            if (request.Id.HasValue)
            {
                var Editmodel = await _unitOfWork.Expenses.GetAll().Where(e => e.Id == request.Id)
                    .Select( e => new AddExpenseDto
                {
                    Id = e.Id,
                    Amount = e.Amount,
                    Date = e.Date,
                    Description = e.Comment,
                    CategoryId = e.ExpenseCategoryId,
                    TreasuryId = e.TreasuryId,
                   
                }).FirstOrDefaultAsync();


                if(Editmodel == null)
                {
                    throw new Exception("حدث خطا لا يوجد مصروف بهذا الرقم");
                }

                Editmodel.ExCategory = Category;
                Editmodel.Treasury = Treasury;


                return Editmodel;
            }

            return new AddExpenseDto
            {
                ExCategory = Category,
                Treasury  = Treasury

            };
        }
    }
}
