using baYan.Data.Data;
using baYan.Domain.Interfaces;

namespace baYan.Data.BaseRepository
{
    public class BaseRepo<T> :IBaseRepo<T> where T : class
    {
        private readonly AppDbContext _context;

        public BaseRepo(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<T> GetAll()
        {
           return _context.Set<T>();
           
        }

        public async Task<T?> GetBy(object id)
        {
            var model = await _context.Set<T>().FindAsync(id);
            
            return model == null ? null : model;
        }

        public async Task<T> AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            return entity;
        }   

        public async Task<T> Edit(T entity)
        { 
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task AddRange(IEnumerable<T> entities)
        {
            await _context.Set<T>().AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task<string> Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
           var save =  await _context.SaveChangesAsync();

           var Ruslt = save == 1 ? "Success" : "Faild";

             return Ruslt;
        }   

    }
}
