using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.Users.Commands.AddUser;
using baYan.Application.Featuers.Users.Commands.Login;
using baYan.Application.Featuers.Users.DTO;
using baYan.Application.Featuers.Users.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IMediator mediator, IUserServices userServices) : ControllerBase
    {

        private readonly IMediator _mediator = mediator;
        private readonly IUserServices _userServices = userServices;

        

        [HttpPost("LogIn")]
        public async Task<IActionResult> LogIn([FromBody] LoginDto dto)
        {
            var (State , UserName) = await _mediator.Send(new UserLoginCommand(dto));
            if (!State) return BadRequest();

            return Ok(UserName);
        }


        [HttpPost("LogOut")]
        public async Task<IActionResult> LogOut()
        {
            await _userServices.LogOutAsync();
            return Ok();

        }


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllUsers()
        {
            var Users = await _mediator.Send(new GetAllUsersQuery());

            return Ok(Users);
        }
        
        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            var result = await _mediator.Send(new CreateUserCommand(dto));
            return Ok(result);
        }
    }
}
