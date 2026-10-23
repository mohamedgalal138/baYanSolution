using baYan.Application.Featuers.Users.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Users.Queries.GetAll
{
    public record  GetAllUsersQuery : IRequest<List<GetAllUsersDto>>;
}
