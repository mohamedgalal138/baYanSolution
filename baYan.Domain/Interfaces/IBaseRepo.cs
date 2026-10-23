using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace baYan.Domain.Interfaces
{
    public interface IBaseRepo<T> where T : class
    {

        IQueryable<T> GetAll();
        Task<T?> GetBy(object id);
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task AddRange(IEnumerable<T> entities);
        Task<T> Edit(T entity);
        Task<string> Delete(T entity);

    }
}
