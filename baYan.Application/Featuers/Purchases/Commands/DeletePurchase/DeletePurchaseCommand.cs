using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Purchases.Commands.DeletePurchase
{
    public class DeletePurchaseCommand(int id) : IRequest<string>
    {
        public int Id  = id;
    }
}
