using baYan.Application.Featuers.Inventories.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Inventories.Queries.GetInventorybyId
{
    public class GetInventorybyIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetInventorybyIdQuery , AddInventoryDto?>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<AddInventoryDto?> Handle(GetInventorybyIdQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Inventories.GetAll()
                .Select(e=> new AddInventoryDto
            {
                Id = e.Id,
                Name = e.Name,
                Location = e.Location,

            })
                .FirstOrDefaultAsync(e=> e.Id == request.Id , cancellationToken);

            if (model != null)
            {
                return model;
            }
            else
                return null;

        }
    }
}
