using baYan.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Interfaces
{
    public interface IExcelService
    {
      Task<MemoryStream> GenerateSalesExcel(string JsonData);

      Task<MemoryStream> GeneratePaidExcel(string JsonData);


    }
}
