using baYan.Application.Featuers.Invoices.Commands.AddInvoice;
using baYan.Application.Featuers.Invoices.Commands.DeleteInvoice;
using baYan.Application.Featuers.Invoices.Queries.GetAll;
using baYan.Application.Featuers.Invoices.Queries.GetInvoicebyId;
using baYan.Application.Featuers.Invoices.Queries.GetInvoicePayments;
using baYan.Application.Featuers.Invoices.Queries.GetInvoiceRefunds;
using baYan.Application.Featuers.Invoices.Queries.GetInvoiceView;
using baYan.Domain.DTO;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesInvoiceController(IMediator mediator) : ControllerBase
    {

        private readonly IMediator _mediator = mediator;

        [HttpGet("GetAll")]
        public async Task<IActionResult> Index(int? ClientId , int? InvoiceId, DateTime? Date)
        {
            var model = await _mediator.Send(new GetAllInvoicesQuery(ClientId, InvoiceId, Date));
            return Ok(model);
        }


        [HttpGet]
        public IActionResult Create(int? clientid, string? clientName)
        {
            var model = new InvoiceViewModel();

            if (clientid.HasValue)
            {
                model.ClientId = clientid.Value;
                model.ClientName = clientName;
            }

            return Ok(model);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Add([FromBody]AddInvoiceDto invoice)
        {
            if (invoice.Id != 0)
            {
               // var modelId = await _mediator.Send(new EditInvoiceCommand(invoice));
                return Ok();

            }

            var Id = await _mediator.Send(new AddInvoiceCommand(invoice));
            return Ok(Id);


        }


        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int Id)
        {
            var model = await _mediator.Send(new GetInvoicebyIdQuery(Id));

            return Ok(model);
        }

        [HttpGet("ViewInvoice/{id:int}")]
        public async Task<IActionResult> ViewInvoice(int id)
        {
            var model = await _mediator.Send(new GetInvoiceViewQuery(id));

            return Ok(model);
        }

        [HttpPost("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteInvoiceCommand(id));

            return Ok();
        }

        [HttpGet("InvoiceRefunds/{id:int}")]
        public async Task<IActionResult> GetRefunds(int id)
        {
            var model = await _mediator.Send(new GetInvoiceRefundsQuery(id));
            return Ok(model);
        }

        [HttpGet("InvoicePayments/{id:int}")]
        public async Task<IActionResult> GetPayments(int id)
        {
            var model = await _mediator.Send(new GetInvoicePaymentsQuery(id));
            return Ok(model);
        }

        //public async Task<IActionResult> GetInvoicePdf(int InvoiceId)
        //{
        //    var modelPdf = JsonConvert.DeserializeObject<InvoiceViewModel>(TempData["modelPdf"].ToString());
        //    InvoicePdf pdf = new(modelPdf);
        //    var PDF = pdf.GeneratePdf();
        //    TempData
        //    return File(PDF, "application/pdf", $" فاتورة رقم {modelPdf.InvoiceId}.pdf");
        //}
    }
}
