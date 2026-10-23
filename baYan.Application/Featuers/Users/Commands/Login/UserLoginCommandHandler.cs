using baYan.Application.Common.Interfaces;
using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Users.Commands.Login
{
    public class UserLoginCommandHandler(IUserServices userServices) : IRequestHandler<UserLoginCommand , (bool , string)>
    {
        private readonly IUserServices _userServices = userServices;

        public async Task<(bool, string)> Handle(UserLoginCommand request, CancellationToken cancellationToken)
        {

            var (State, UserName) = await _userServices.LoginAsync(request.Dto);

            return (State, UserName);
        }
    }
}
