using baYan.Application.Featuers.CashClients.Queries.GetClientbySearch;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CashClientController(IMediator mediator ) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;



        [HttpGet("Search")]
        public async Task<IActionResult> Search(string str , CancellationToken cancellationToken)
        {
            var query = await _mediator.Send( new GetCashClientbySearchQuery(str , cancellationToken));
            return Ok(query);
        }



    }
}
