using baYan.Application.Featuers.Invoices.Queries.GetInvoicebyId;
using baYan.Application.Featuers.SalesRefund.Commands.AddRefund;
using baYan.Application.Featuers.SalesRefund.Commands.DeleteRefund;
using baYan.Application.Featuers.SalesRefund.DTO;
using baYan.Application.Featuers.SalesRefund.Queries.GetAll;
using baYan.Application.Featuers.SalesRefund.Queries.GetById;

using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesRefundsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet("GetAll")]
        public async Task<IActionResult> Index(int? Id, int? ClientId, DateTime? Date)
        {
            var model = await _mediator.Send(new GetAllRefundsQuery(Id, ClientId, Date));
            return Ok(model);
        }


        [HttpGet]
        public async Task<ActionResult> Create(int invoiceid)
        {
            var model = await _mediator.Send(new GetInvoicebyIdQuery(invoiceid));

            return Ok(model);
        }

        public async Task<IActionResult> Edit(int id)
        {


            return Ok();
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Add([FromBody] AddSalesRefundDto refund)
        {

            var Id = await _mediator.Send(new AddRefundCommand(refund));
            return Ok(Id);
        }


        [HttpGet("ViewRefund/{id:int}")]
        public async Task<IActionResult> ViewRefund(int id)
        {
            var model = await _mediator.Send(new GetSalesRefundQuery(id));
            return Ok(model);
        }



        [HttpPost("{id:int}/Delete")]
        public async Task<IActionResult> Delete(int id)
        {

            var Reslt = await _mediator.Send(new DeleteRefundCommand(id));
            return Ok();
        }

    }
}
