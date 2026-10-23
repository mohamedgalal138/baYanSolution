using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.Suppliers.Dto;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetAll
{
    public class GetAllSuppliersQueryHandler(IUnitOfWork unitOfWork , IPagenationService<SupplierIndexDto> service) : IRequestHandler<GetAllSuppliersQuery , PageResultResponse<SupplierIndexDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<SupplierIndexDto> _Service = service;

        public async Task<PageResultResponse<SupplierIndexDto>> Handle(GetAllSuppliersQuery request, CancellationToken cancellationToken)
        {

            var model = _unitOfWork.Suppliers.GetAll().Select(s => new SupplierIndexDto
            {
                Id = s.Id,
                Name = s.Name,
                Balance = 1
            });

            if(!string.IsNullOrWhiteSpace(request.name))
                model = model.Where(e=> e.Name.Contains(request.name));

            if (request.Id.HasValue)
                model = model.Where(e => e.Id == request.Id);


            if (request.invoiceNo.HasValue)
                model = _unitOfWork.Suppliers.GetAll()
                .Where(e => e.Purchase.Any(s=> s.Id == request.invoiceNo))
                .Select(e => new SupplierIndexDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Balance = 1
                });


            var Pagenation = await _Service.Pagenation(model, 1, 25);

            var Result = new PageResultResponse<SupplierIndexDto>()
            {
                model = Pagenation,
                ModelCount = await model.CountAsync(),
                Page = 1,
                PageSize = 25
            };

            return Result;

        }
    }
}
