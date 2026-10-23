using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Commands.EditInvoice
{
    public class EditInvoiceCommand(InvoiceViewModel model) : IRequest<int>
    {
        public InvoiceViewModel _model  = model;
    }
}
