using baYan.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Common.Interfaces
{
    public interface IPagenationService<T> where T : class
    {
        Task<IEnumerable<T>> Pagenation(IQueryable<T> Source , int Page , int PageSize );
    }
}
