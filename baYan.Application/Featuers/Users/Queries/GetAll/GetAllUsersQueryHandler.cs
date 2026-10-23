using baYan.Application.Featuers.Users.DTO;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Featuers.Users.Queries.GetAll
{
    public class GetAllUsersQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllUsersQuery , List<GetAllUsersDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<GetAllUsersDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {

            var Users = await _unitOfWork.Users.GetAll().Select(u=> new GetAllUsersDto
            {
                UserId = u.Id,
                Email = u.Email,
                JobTitle = u.JobTitle,
                UserName = u.FullName
            }).ToListAsync();

            return Users;
        }
    }
}
