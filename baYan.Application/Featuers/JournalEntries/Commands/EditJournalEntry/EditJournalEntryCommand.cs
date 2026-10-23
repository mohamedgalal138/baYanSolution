using baYan.Application.Featuers.JournalEntries.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.JournalEntries.Commands.EditJournalEntry
{
    public class EditJournalEntryCommand(AddJournalEntryDTO model) : IRequest<int>
    {
        public AddJournalEntryDTO _model  = model;
    }
}
