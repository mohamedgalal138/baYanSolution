using baYan.Application.Featuers.Clients.DTO;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Queries.GetById
{
    public record GetClientByIdQuery(int Id) : IRequest<AddClientDto>;
}
