using baYan.Application.Featuers.Users.DTO;
using MediatR;

namespace baYan.Application.Featuers.Users.Commands.Login
{
    public record  UserLoginCommand(LoginDto Dto) : IRequest<(bool State , string UserName)>;
}
