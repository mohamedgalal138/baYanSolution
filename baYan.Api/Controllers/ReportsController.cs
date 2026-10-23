using baYan.Application.Featuers.InvoicesReport.Queries;
using baYan.Application.Featuers.PaymentsReport.Queries;
using baYan.Data.Data;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController(IMediator mediator, IExcelService excel, AppDbContext context) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;
        private readonly IExcelService _Excel = excel;
        private readonly AppDbContext _context = context;

        [HttpGet("Invoices-Report")]
        public async Task<IActionResult> GetInvoicesReport(string? from, string? to, int? ClientId, int? state)
        {
            var result = await _mediator.Send(new GetInvoicesReportQuery(from, to, ClientId, state));

            return Ok(result);
        }

        [HttpGet("Payments-Report")]
        public async Task<IActionResult> GetPaymentsReport(string? from, string? to, int? ClientId, int? PayMethod, int? Treasury)
        {
            var result = await _mediator.Send(new GetPaymentsReportQuery(from, to, ClientId, PayMethod, Treasury));

            return Ok(result);
        }


        [HttpGet("Report-Excel")]
        public async Task<IActionResult> GetReportExcel(string Data)
        {
            var stream = await _Excel.GenerateSalesExcel(Data);

            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Report.xlsx");
        }

        public async Task<IActionResult> GetReportPdf()
        {


            return File("application/pdf", "Report.pdf");
        }

    }
}
