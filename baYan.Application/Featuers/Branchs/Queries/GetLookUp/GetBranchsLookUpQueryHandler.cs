using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Branchs.Queries.GetLookUp
{
    public class GetBranchsLookUpQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetBranchsLookUpQuery , List<LookUpDTO>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<LookUpDTO>> Handle(GetBranchsLookUpQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Branches.GetAll().Select(e => new LookUpDTO
            {
                Id = e.Id,
                Name = e.Name,

            }).ToListAsync();
            return list;
        }
    }
}
