using baYan.Application.Common.Interfaces;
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

namespace baYan.Application.Featuers.Expenses.Queries.GetAll
{
    public class GetAllExpensesQueryHandler(IUnitOfWork unitOfWork , IPagenationService<ExpensesDto> pagenation) : 
        IRequestHandler<GetAllExpensesQuery , PageResultResponse<ExpensesDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<ExpensesDto> _pagenation = pagenation;

        public async Task<PageResultResponse<ExpensesDto>> Handle(GetAllExpensesQuery request, CancellationToken cancellationToken)
        {
            var model = _unitOfWork.Expenses.GetAll().Select(e => new ExpensesDto
            {
                Id = e.Id,
                Amount = e.Amount,
                Date = e.Date,
                CategoryId = e.ExpenseCategoryId,
                TreasuryId = e.TreasuryId,
                CategoryName = e.category.Name,
                TreasuryName = e.Treasury.Name,
                Description = e.Comment
            });

            if(request.Id.HasValue)
                model = model.Where(e=> e.Id == request.Id);

            if(request.TreasuryId.HasValue)
                model = model.Where(e=> e.TreasuryId == request.TreasuryId);

            if(request.CategoryId.HasValue)
                model = model.Where(e=> e.CategoryId == request.CategoryId);

            if (request.Date.HasValue)
                model = model.Where(e=> e.Date == request.Date);
            


            var PageModel = await _pagenation.Pagenation(model, 1, 25);


            return new PageResultResponse<ExpensesDto>
            {
                model = PageModel,
                ModelCount = await model.CountAsync(),
                Page = 1,
                PageSize = 25

            };


        }
    }
}
