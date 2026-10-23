using baYan.Application.Featuers.Treasuries.DTO;
using baYan.Application.Featuers.Treasuries.Queries.Lookup;
using baYan.Application.Featuers.Treasury.Commands.AddTreasury;
using baYan.Application.Featuers.Treasury.Commands.EditTreasury;
using baYan.Application.Featuers.Treasury.Queries.GetAll;
using baYan.Application.Featuers.Treasury.Queries.GetById;
using baYan.Application.Featuers.Treasury.Queries.GetTreasuryDetails;
using baYan.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TreasuriesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;


        [HttpGet("GetAll")]
        public async Task<IActionResult> Index() => Ok(await _mediator.Send(new GetTreasuriesQuery()));


        [HttpPost("Create")]
        public async Task<IActionResult> Add([FromBody]AddTreasuryDto treasury)
        {
            
            if (treasury.Id != 0)
            {
                await _mediator.Send(new EditTreasuryCommand(treasury));
                return Ok();
            }

            var Respons =   await _mediator.Send(new AddTreasuryCommand(treasury));
            if (!Respons) return BadRequest(Respons);

            return Ok(Respons);

        }


        [HttpGet("GetbyId/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _mediator.Send(new GetTreasuryQuery(id));
            if (model == null) return NotFound();

            return Ok(model);
        }


        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> ViewDetails(int id)
        {
            var model = await _mediator.Send(new GetTreasuryDetailsQuery(id));
            return Ok(model);
        }


        [HttpGet("LookUp")]
        public async Task<IActionResult> LookUp()
        {
            var model = await _mediator.Send(new TreasuryLookUpQuery());
            return Ok(model);
        }


    }
}
