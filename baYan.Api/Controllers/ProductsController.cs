using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.Products.Commands.AddProduct;
using baYan.Application.Featuers.Products.Commands.AddProductsFromFile;
using baYan.Application.Featuers.Products.Commands.EditProduct;
using baYan.Application.Featuers.Products.DTO;
using baYan.Application.Featuers.Products.Queries.GetAllProducts;
using baYan.Application.Featuers.Products.Queries.GetProduct;
using baYan.Application.Featuers.Products.Queries.GetProductByCode;
using baYan.Application.Featuers.Products.Queries.GetProductsbyCategoryId;
using baYan.Application.Featuers.Products.Queries.GetProductToJson;
using baYan.Application.Featuers.Products.Queries.GetProductView;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IMediator mediator, IProductServices services) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;
        private readonly IProductServices _services = services;

        [HttpGet("download-excel")]
        public async Task<IActionResult> DownLoadExcelModel()
        {
            var ExcelModel = await _services.GetExcelProductModel();

            return File(ExcelModel, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ProductModel.xlsx");
        }


        [HttpPost("upload-excel")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            if (file == null || file.Length <= 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var Result = await _mediator.Send(new AddProductsRangeCommand(file));
            if (Result != "Succses")
            {
                return BadRequest(Result);
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet("GetAll")]
        public async Task<IActionResult> Index([FromQuery] string? Search, [FromQuery] int page = 1)
        {
            var model = await _mediator.Send(new GetAllProductsQuery(Search, page));

            return Ok(model);
        }

        [HttpGet("GetByCategoryId/{CategoryId:int}")]
        public async Task<IActionResult> GetProductsbyCategoryId(int CategoryId)
        {
            var Products = await _mediator.Send(new GetProductsByCategoryIdQuery(CategoryId));
            return Ok(Products);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] AddProductDto prodcut)
        {
            if (prodcut.Id != 0)
            {
                var EditResult = await _mediator.Send(new EditProductCommand(prodcut));
                if (EditResult == 0) return BadRequest(EditResult);

                return Ok(EditResult);

            }
            var Result = await _mediator.Send(new AddProductCommand(prodcut));
            if (Result != "Succses") return BadRequest(Result);

            return Ok(Result);
        }


        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var Product = await _mediator.Send(new GetProductQuery(id));
            if (Product == null) return BadRequest("هذا المنتج غير موجود حاليا");

            return Ok(Product);
        }


        [HttpGet("View/{id:int}")]
        public async Task<IActionResult> ViewProduct(int id)
        {
            var model = await _mediator.Send(new GetProductLogsQuery(id));

            return Ok(model);
        }


        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts(string value, CancellationToken cancellationToken = default)
        {
            var products = await _mediator.Send(new GetProductToJsonQuery(value, cancellationToken));

            return Ok(products);
        }


        [HttpGet("GetByCode")]
        public async Task<IActionResult> GetProductByCode(string code)
        {
            var product = await _mediator.Send(new GetProductByCodeQuery(code));
            if (product == null) return NotFound();
            return Ok(product);
        }
    }
}
