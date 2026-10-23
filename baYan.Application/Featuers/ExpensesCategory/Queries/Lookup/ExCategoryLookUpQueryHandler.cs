using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ExpensesCategory.Queries.Lookup
{
    public class ExCategoryLookUpQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler< ExCategoryLookUpQuery , List<LookUpDTO>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
       
        public async Task<List<LookUpDTO>> Handle(ExCategoryLookUpQuery request, CancellationToken cancellationToken)
        {
            var lookup = await _unitOfWork.ExpenseCategories.GetAll().Select(c => new LookUpDTO
            {
                Id = c.Id,
                Name = c.Name,

            }).ToListAsync();

            return lookup;
        }
    }
}
