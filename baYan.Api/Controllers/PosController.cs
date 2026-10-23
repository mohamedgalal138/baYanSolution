using baYan.Application.Featuers.POS.Commands.AddNew;
using baYan.Application.Featuers.POS.DTO;
using baYan.Application.Featuers.POS.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PosController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] AddPosDto posDto)
        {
            var result = await _mediator.Send(new AddNewPosCommand(posDto));
            if (!result.Sucses) return BadRequest();

            return Ok(result.Id);
        }

        [HttpGet("GetbyId")]
        public async Task<IActionResult>GetbyId(int Id)
        {
            return Ok();
        }



        [HttpGet("Index")]
        public async Task<IActionResult>GetAll(int? PosId, DateOnly? Date, int? ClientId, int? BranchId, int? TreasuryId, int? InventoryId)
        {
            var result = await _mediator.Send( new GetAllPosQuery(PosId , Date , ClientId , BranchId , TreasuryId , InventoryId));

            return Ok(result);
        }



        public async Task<IActionResult>Delete()
        {
            return Ok();
        }

    }
}
