using baYan.Application.Featuers.Branchs.Queries.GetLookUp;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;


        [HttpGet("LookUp")]
        public async Task<IActionResult>GetLookUp()
        {
            var list = await _mediator.Send(new GetBranchsLookUpQuery());

            return Ok(list);
        }

    }
}
