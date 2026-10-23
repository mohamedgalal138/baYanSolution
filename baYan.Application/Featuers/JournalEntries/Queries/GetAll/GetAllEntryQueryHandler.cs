using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.JournalEntries.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Featuers.JournalEntries.Queries.GetAll
{
    public class GetAllEntryQueryHandler(IUnitOfWork unitOfWork , IPagenationService<JournalEntriesDTO> pagenationService) : IRequestHandler<GetAllEntryQuery, PageResultResponse<JournalEntriesDTO>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<JournalEntriesDTO> _pagenationService = pagenationService;

        public async Task<PageResultResponse<JournalEntriesDTO>> Handle(GetAllEntryQuery request, CancellationToken cancellationToken)
        {
            var entries =  _unitOfWork.JournalEntry.GetAll();

            if (request.EntryId.HasValue)
                entries = entries.Where(e => e.Id == request.EntryId.Value);

            if (request.Date.HasValue)
            {
                var date = request.Date.Value;
                entries = entries.Where(e => e.Date == date);
            }

            var entriesDTO = entries.OrderByDescending(e=> e.Id).Select(e => new JournalEntriesDTO
            {
                Id = e.Id,
                Date = e.Date,
                CreatedAt = e.CreatedAt,
                ToTal = e.Details.Sum(d => d.Credit ?? 0)
            }).AsQueryable();


            var Page = await _pagenationService.Pagenation(entriesDTO , 1 , 25);


            var PageModel = new PageResultResponse<JournalEntriesDTO>()
            {
                model = Page,
                ModelCount = await entriesDTO.CountAsync(),
                Page = 1,
                PageSize = 25
            };

            return PageModel;
        }
    }
}
