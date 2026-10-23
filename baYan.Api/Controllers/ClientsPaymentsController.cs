using baYan.Application.Featuers.Payments.Commands.AddPayment;
using baYan.Application.Featuers.Payments.Commands.DeletePayment;
using baYan.Application.Featuers.Payments.Commands.EditPayment;
using baYan.Application.Featuers.Payments.Queries.GetAll;
using baYan.Application.Featuers.Payments.Queries.GetById;
using baYan.Application.Featuers.Payments.Queries.GetPaymentView;
using baYan.Application.Featuers.Payments.Queries.SetUpPayment;
using baYan.Data.Data;
using baYan.Domain.DTO;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsPaymentsController(AppDbContext context, IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;


        [HttpGet("GetAll")]
        public async Task<IActionResult> Index(int? ClientId, int? InvoiceId, int? PaymentId, DateTime? Date)
        {
            var model = await _mediator.Send(new GetAllPaymentsQuery(ClientId, InvoiceId, PaymentId, Date));
            return Ok(model);
        }

        [HttpGet("SetUp-CreatePayments")]
        public async Task<IActionResult> CreatePayment(int ClientId, int? InvoiceId)
        {
            var model = await _mediator.Send(new SetUpPaymentQuery(ClientId, InvoiceId));

            return Ok(model);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> AddPayment([FromBody]AddPaymentViewModel model)
        {
            var Id = await _mediator.Send(new AddPaymentCommand(model));
            return Ok(Id);

        }

        [HttpGet("View/{id:int}")]
        public async Task<IActionResult> PaymentView(int id)
        {
            var model = await _mediator.Send(new GetPaymentViewQuery(id));
            return Ok(model);
        }

        [HttpGet("GetbyId/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _mediator.Send(new GetPaymentByIdQuery(id));

            return Ok(model);
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit([FromBody]AddPaymentViewModel model)
        {
            var PayModel = await _mediator.Send(new EditPaymentCommand(model));

            return Ok();
        }

        [HttpGet("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var Ruslt = await _mediator.Send(new DeletePaymentCommand(id));

            return Ok();
        }
    }
}
