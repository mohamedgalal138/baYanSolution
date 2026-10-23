using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasuries.Queries.Lookup
{
    public class TreasuryLookupQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<TreasuryLookUpQuery, List<LookUpDTO>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<List<LookUpDTO>> Handle(TreasuryLookUpQuery request, CancellationToken cancellationToken)
        {
            var lookup = await _unitOfWork.Treasuries.GetAll().Select(t => new LookUpDTO
            {
                Id = t.Id,
                Name = t.Name
            }).ToListAsync();

            return lookup;
        }

    }
}
