using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly MfimsDbContext context;
        protected readonly DbSet<T> dbSet;

        public GenericRepository(MfimsDbContext context)
        {
            this.context = context;
            this.dbSet = context.Set<T>();
        }




        public async Task AddAsync(T entity)
        {
            await dbSet.AddAsync(entity);
        }



        public async Task<IEnumerable<T>> FindAsync(
    Expression<Func<T, bool>> predicate,
    Func<IQueryable<T>, IQueryable<T>> include = null)
        {
            IQueryable<T> query = context.Set<T>();

            if (include != null)
                query = include(query);

            return await query.Where(predicate).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await dbSet.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await dbSet.FindAsync(id);
        }

        public void Update(T entity)
        {
            dbSet.Update(entity);
        }
        public void Delete(T entity)
        {
            dbSet.Remove(entity);
        }
    }
}
