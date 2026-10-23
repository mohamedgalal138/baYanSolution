using baYan.Application.Featuers.Inventories.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Inventories.Queries.GetAllInventories
{
    public class GetInventoriesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetInventoriesQuery, List<GetInventoriesDto>>
    {
        private readonly IUnitOfWork _unitofwork = unitOfWork;

        public async Task<List<GetInventoriesDto>> Handle(GetInventoriesQuery request, CancellationToken cancellationToken)
        {
            var List = await _unitofwork.Inventories.GetAll().Select(i => new GetInventoriesDto
            {
                Id = i.Id,
                Name = i.Name,
                Location = i.Location,
                //ItemsCount = i.Products.Count(),
                //TotalQuantity = i.Products.Sum(p => p.Quantity)
            }).ToListAsync();


            return List;
        }
    }
}
