using baYan.Application.Featuers.Clients.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Queries.GetClientbyIdToJson
{
    public class GetClientbyIdToJsonQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetClientbyIdToJsonQuery, GetAllClientsDto>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<GetAllClientsDto> Handle(GetClientbyIdToJsonQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Clients.GetAll().Where(e => e.Id == request.Id).Select(e => new GetAllClientsDto
            {
                Id = e.Id,
                Name = e.Name,
                Balance = e.Balance,
                Code = e.Code,
           
            }).FirstOrDefaultAsync();

            return model ?? new GetAllClientsDto();
        }
    }
}
