using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.CashClients
{
    public interface ICashClientServices
    {
        Task<List<CashClientLookUpDTO>> GetCashClientbySearch(string str, CancellationToken cancellationToken);
    }
}
