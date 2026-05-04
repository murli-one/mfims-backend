using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IGenericRepository<T> where T : class
    {

        Task<T> GetByIdAsync(int id);

        Task<IEnumerable<T>> GetAllAsync();

        Task<IEnumerable<T>> FindAsync( Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IQueryable<T>> include = null );

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);



    }
}
