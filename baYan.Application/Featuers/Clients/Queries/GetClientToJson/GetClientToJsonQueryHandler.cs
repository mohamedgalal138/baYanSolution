using baYan.Application.Featuers.Clients.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Queries.GetClientToJson
{
    public class GetClientToJsonQueryHandler (IUnitOfWork unitOfWork) : IRequestHandler<GetClientToJsonQuery,List<GetAllClientsDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<GetAllClientsDto>> Handle(GetClientToJsonQuery request, CancellationToken cancellationToken)
        {
            var search = request.value.Split(' ' , StringSplitOptions.RemoveEmptyEntries);

            var model = await _unitOfWork.Clients.GetAll().Where(e=> search.All(s => e.Name.Contains(s)) 
                || search.All(s=> e.Code.Contains(s)) ).Select( e=> new GetAllClientsDto
            {
                Id = e.Id,
                Name = e.Name,
                Balance = e.Balance,
                Code = e.Code

            }).ToListAsync();

            return model;


        }
    }
}
