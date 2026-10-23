using baYan.Domain.Enums;
using baYan.Domain.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Common.Interfaces
{
    public interface IProductServices
    {
        Task<MemoryStream> GetExcelProductModel();
        Task<IEnumerable<Product>> UpLoadExcelFile(IFormFile file);

    }
}
