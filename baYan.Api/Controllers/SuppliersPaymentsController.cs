using baYan.Application.Featuers.SupplierPayment.Commands.AddPayment;
using baYan.Application.Featuers.SupplierPayment.Commands.DeletePayment;
using baYan.Application.Featuers.SupplierPayment.Commands.EditPayment;
using baYan.Application.Featuers.SupplierPayment.DTO;
using baYan.Application.Featuers.SupplierPayment.Queries.GetById;
using baYan.Application.Featuers.SupplierPayment.Queries.GetPaymentFormData;
using baYan.Application.Featuers.SupplierPayment.Queries.GetPaymentToEdit;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersPaymentsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet("GetAll")]
        public async Task<IActionResult> Index(DateTime? Date, int? PaymentId, int? InvoiceId, int? SupplierId)
        {
            var model = await _mediator.Send(new GetAllPaymentQuery(Date, PaymentId, InvoiceId, SupplierId));
            return Ok(model);
        }

        [HttpGet("SetUp-Create")]
        public async Task<IActionResult> Create(int? InvoiceId, int SupplierId)
        {
            var model = await _mediator.Send(new GetPaymentFormDataQuery(InvoiceId, SupplierId));
            return Ok(model);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody]AddSupplierPaymentDTO model)
        {
            if (model.Id != 0)
            {
                var Id = await _mediator.Send(new EditSupplierPaymentCommand(model));
                return Ok(Id);
            }

            var Result = await _mediator.Send(new AddSupplierPaymentCommand(model));
            if (!Result.Item1) return NotFound();

            return Ok(Result);
        }

        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _mediator.Send(new GetToEditQuery(id));

            return Ok(model);
        }

        [HttpGet("View/{id:int}")]
        public async Task<IActionResult> ViewPayment(int id)
        {
            var model = await _mediator.Send(new GetSupplierPaymentQuery(id));
            return Ok(model);
        }

        [HttpPost("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeletePaymentCommand(id));

            return Ok(result);
        }

    }
}
