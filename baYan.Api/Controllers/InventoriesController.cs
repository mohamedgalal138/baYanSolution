using baYan.Application.Featuers.Inventories.Commands.AddInventory;
using baYan.Application.Featuers.Inventories.Commands.EditInventory;
using baYan.Application.Featuers.Inventories.DTO;
using baYan.Application.Featuers.Inventories.Queries.GetAllInventories;
using baYan.Application.Featuers.Inventories.Queries.GetInventoriesNames;
using baYan.Application.Featuers.Inventories.Queries.GetInventorybyId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoriesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet("GetAll")]
        public async Task<IActionResult> Index()
        {


            var Inventories = await _mediator.Send(new GetInventoriesQuery());
            return Ok(Inventories);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Add([FromBody]AddInventoryDto InventoryDto)
        {
            if(InventoryDto.Id!=0)
            {
                var Message = await _mediator.Send(new EditInventoryCommand(InventoryDto));
                if (Message == "تم التعديل")
                {
                    return Ok(Message);
                }
                else
                    return BadRequest(Message);

            }

            var Result = await _mediator.Send(new AddInventoryCommand(InventoryDto));
            if(Result == "تم بنجاح")
            {
               return Ok(Result);
            }
            return BadRequest(Result);
        }

        [HttpGet("GetbyId")]
        public async Task<IActionResult>GetbyId(int id)
        {
            var model = await _mediator.Send(new GetInventorybyIdQuery(id));

            return Ok(model);
        }


        [HttpGet("LookUp")]
        public async Task<IActionResult> GetInventoriesNames()
        {
            var Names = await _mediator.Send(new GetInventoriesNamesQuery());

            return Ok(Names);
        }



    }
}
