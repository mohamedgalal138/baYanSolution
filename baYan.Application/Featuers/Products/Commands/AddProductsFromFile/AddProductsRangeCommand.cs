using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Commands.AddProductsFromFile
{
    public record AddProductsRangeCommand(IFormFile File) : IRequest<string>;
    
}
