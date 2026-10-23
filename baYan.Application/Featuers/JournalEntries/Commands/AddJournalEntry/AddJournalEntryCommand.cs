using baYan.Application.Featuers.JournalEntries.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.JournalEntries.Commands.AddJournalEntry
{
    public record AddJournalEntryCommand(AddJournalEntryDTO _model) : IRequest<int>;
    
}
