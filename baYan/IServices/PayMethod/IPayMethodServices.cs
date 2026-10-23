using baYan.Pages.PayMethod.PayMethodIndex;
using baYan.Pages.Pos.AddNew;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.PayMethod
{
    public interface IPayMethodServices
    {
        Task<List<PayMethodDto>> GetAll();
        Task Create(PayMethodDto dto);
        Task UpdateState(int Id);
        Task<PayMethodDto> GetById(int Id);
        Task<List<LookUpDTO>> GetLookUps();
    }
}
