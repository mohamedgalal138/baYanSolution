using baYan.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Data.Services
{
    public class PagenationService<T> : IPagenationService<T> where T : class
    {

        public async Task<IEnumerable<T>> Pagenation(IQueryable<T> Source, int Page, int PageSize )
        {
            if (Page <= 0)
                Page = 1;

            return await Source.Skip((Page - 1) * PageSize).Take(PageSize).ToListAsync();
        }
    }
}
