using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Inventories.Queries.GetInventoriesNames
{
    public class GetInventoriesNamesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetInventoriesNamesQuery,List<LookUpDTO>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<LookUpDTO>> Handle(GetInventoriesNamesQuery request, CancellationToken cancellationToken)
        {
            var Names = await _unitOfWork.Inventories.GetAll().Select(e => new LookUpDTO
            {
                Id = e.Id,
                 Name = e.Name,
            }).ToListAsync();

            return Names;
        }
    }
}
