using baYan.Application.Featuers.Treasuries.DTO;
using baYan.Application.Featuers.Treasury.Queries.GetAll;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasuries.Queries.GetAll
{
    public class GetTreasuriesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetTreasuriesQuery, IEnumerable<TreasuriesDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        
        public async Task<IEnumerable<TreasuriesDto>> Handle(GetTreasuriesQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Treasuries.GetAll().Select(t => new TreasuriesDto
            {
                Id = t.Id,
                Name = t.Name,
                Balance = t.payments.Sum(e=> e.Amount) - t.SupplierPayments.Sum(e=> e.Amount) - t.expenses.Sum(e=> e.Amount) 

            }).ToListAsync();

            return model;
        }
    }
}
