using baYan.Application.Featuers.Purchases.Commands.AddPurchase;
using baYan.Application.Featuers.Purchases.Commands.DeletePurchase;
using baYan.Application.Featuers.Purchases.Commands.EditPurchase;
using baYan.Application.Featuers.Purchases.Queries.GetAll;
using baYan.Application.Featuers.Purchases.Queries.GetPurchasebyId;
using baYan.Application.Featuers.Purchases.Queries.GetViewPurchase;
using baYan.Domain.DTO;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseInvoiceController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet("GetAll")]
        public async Task<IActionResult> Index([FromQuery]int? purchaseid,[FromQuery] DateTime? date,[FromQuery] int? supplierid)
        {
            var model = await _mediator.Send(new GetAllPurchaseQuery(purchaseid, date, supplierid));
            return Ok(model);
        }


        [HttpGet("GetbyId/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _mediator.Send(new GetPurchaseQuery(id));

            return Ok(model);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] AddPurchaseDto model)
        {
            if (model.Id != 0)
            {
                var ModelId = await _mediator.Send(new EditPurchaseCommand(model));
                return Ok(ModelId);
            }

            var Id = await _mediator.Send(new AddPurchaseCommand(model));

            return Ok(Id);

        }


        [HttpGet("View/{id:int}")]
        public async Task<IActionResult> ViewPurchase(int id)
        {
            var invoice = await _mediator.Send(new GetViewPurchaseQuery(id));

            return Ok(invoice);
        }

        
        [HttpGet("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var Message = await _mediator.Send(new DeletePurchaseCommand(id));
            return Ok(Message);
        }
    }
}
