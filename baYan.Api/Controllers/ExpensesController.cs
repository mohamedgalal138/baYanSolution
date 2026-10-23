using baYan.Application.Featuers.Expenses.Commands.AddExpense;
using baYan.Application.Featuers.Expenses.Commands.DeleteExpense;
using baYan.Application.Featuers.Expenses.Commands.EditExpense;
using baYan.Application.Featuers.Expenses.DTO;
using baYan.Application.Featuers.Expenses.Queries.AddExpenseSetUp;
using baYan.Application.Featuers.Expenses.Queries.GetAll;
using baYan.Application.Featuers.Expenses.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Writers;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;


        [HttpGet("GetAll")]
        public async Task<IActionResult> Index(int? Id, DateTime? Date, int? TreasuryId, int? CategoryId)
        {
            var model = await _mediator.Send(new GetAllExpensesQuery(Id, Date, TreasuryId, CategoryId));

            return Ok(model);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var model = await _mediator.Send(new SetUpDataQuery(null));

            return Ok(model);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Add(AddExpenseDto expense)
        {
            if (expense.Id != 0)
            {
                var EditId = await _mediator.Send(new EditExpenseCommand(expense));
                return RedirectToAction(nameof(ViewExpense), new { Id = EditId });

            }
            var Id = await _mediator.Send(new AddExpenseCommand(expense));
            return RedirectToAction(nameof(ViewExpense), new { Id });
        }

        [HttpGet("{Id:int}/View")]
        public async Task<IActionResult> ViewExpense(int Id)
        {
            var model = await _mediator.Send(new GetExpenseByIdQuery(Id));
            return Ok(model);
        }

        [HttpGet("{Id:int}/Edit")]
        public async Task<IActionResult> Edit(int Id)
        {
            var model = await _mediator.Send(new SetUpDataQuery(Id));
            return Ok(model);
        }

        //public IActionResult Pdf(ExpensesDto model)
        //{
        //    var pdf = new ExpensesPdf(model);
        //    var bytes = pdf.GeneratePdf(); // يرجع byte array

        //    return File(bytes, "application/pdf", $"مصروف_{model.Id}.pdf");
        //}

        [HttpGet("{Id:int}/Delete")]
        public async Task<IActionResult> Delete(int Id)
        {
            var Massege = await _mediator.Send(new DeleteExpenseCommand(Id));

            return Ok(Massege);
        }

    }
}
