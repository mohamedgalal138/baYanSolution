using baYan.Application.Featuers.TransferBetweenInv.Commands.AddNew;
using baYan.Application.Featuers.TransferBetweenInv.DTO;
using baYan.Application.Featuers.TransferBetweenInv.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransferBetweenInventoriesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _Mediator = mediator;

        [HttpGet("Index")]
        public async Task<IActionResult>GetAll(int? Id, DateTime? Date, int? FromInv, int? ToInv, int? BranchId)
        {
            var model = await _Mediator.Send(new GetAllTransferbwarehouseQuery(Id , Date , FromInv, ToInv, BranchId));
            return Ok(model);
        }



        [HttpGet("GetById/{Id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok();
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] AddTransferBInventoriesDto dto)
        {
            var Result = await _Mediator.Send(new AddTransferBInventoriesCommand(dto));
            if (!Result.Item1) return BadRequest();

            return Ok(Result.Item2);
        }


    }
}
