using baYan.Application.Featuers.Accounts.Commands.AddAccount;
using baYan.Application.Featuers.Accounts.Commands.EditAccount;
using baYan.Application.Featuers.Accounts.DTOs;
using baYan.Application.Featuers.Accounts.Queries.GetAccountsToJson;
using baYan.Application.Featuers.Accounts.Queries.GetAll;
using baYan.Application.Featuers.Accounts.Queries.GetbyId;
using baYan.Application.Featuers.Accounts.Queries.SetUpAccount;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;


        [HttpGet("GetAll")]
        public async Task<IActionResult> Index()
        {
            var model = await _mediator.Send(new GetAllAccountsQuery());
            return Ok(model);
        }


        [HttpGet("SetUp-Create")]
        public async Task<IActionResult>SetUpCreateAccount(int ParentId, int? id)
        {
            if (id.HasValue)
            {
                var Editmodel = await _mediator.Send(new GetAccountByIdQuery(id.Value));
                return Ok(Editmodel);
            }
            var model = await _mediator.Send(new SetUpAccountQuery(ParentId));

            return Ok(model);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAccount([FromBody] AddAccountDto model)
        {
            if(model.Id != 0)
            {
                await _mediator.Send(new EditAccountCommand(model));
                return Ok();
            }

            await _mediator.Send(new AddAccountCommand(model));
            return Ok();
        }

        //[HttpGet("accounts")]
        //public async Task<IActionResult> GetAccounts()
        //{
        //    var model = await _mediator.Send(new GetAccountsToJsonQuery());

        //    return Ok(model);
        //}

        [HttpGet("AccountsLookUp")]
        public async Task<IActionResult>AccountsLookup(string value , CancellationToken cancellationToken)
        {
            var model = await _mediator.Send(new GetAccountsToJsonQuery(value , cancellationToken));

            return Ok(model);
        }
    }
}
