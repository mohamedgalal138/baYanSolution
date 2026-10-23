using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.Branchs
{
    public interface IBranchServices
    {
        Task<List<LookUpDTO>>BranchsLookUp();
        
    }
}
