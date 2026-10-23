using baYan.Application.Featuers.JournalEntries.DTO;
using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.JournalEntries.Queries.GetAll
{
    public record GetAllEntryQuery(int? EntryId , DateTime? Date ) : IRequest<PageResultResponse<JournalEntriesDTO>>;
}
