using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Users.Commands.AddUser
{
    public class CreateUserCommandHandler(IUnitOfWork unitOfWork , UserManager<AppUser> userManager) : IRequestHandler<CreateUserCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly UserManager<AppUser> _userManager = userManager;
        public async Task<bool> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            await _userManager.CreateAsync(new AppUser
                  {
                    UserName = request.Dto.Email,
                    Email = request.Dto.Email,
                    PhoneNumber = request.Dto.PhoneNumber,
                    FullName = request.Dto.FullName,
                    EmailConfirmed = true,
                    JobTitle = request.Dto.JobTitle,
                                
                
                  }, request.Dto.Password);


            return true;
        }
    }
}
