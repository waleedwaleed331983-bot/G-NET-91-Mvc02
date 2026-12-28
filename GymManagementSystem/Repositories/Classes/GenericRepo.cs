using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class GenericRepo<T> : IGenericRepo<T> where T : BaseEntity
    {
        protected readonly MyContextClass _myContextClass;
        protected readonly DbSet<T> _dbSet;
        public GenericRepo(MyContextClass context)
        {
            _myContextClass = context;
            _dbSet = _myContextClass.Set<T>();
        }

        public async Task<int> AddAsync(T entity, CancellationToken ct = default)
        {
            _dbSet.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> expression, CancellationToken ct = default)
        {
            return await _dbSet.AnyAsync(expression, ct);
        }

        public async Task<int> DeleteAsync(T entity, CancellationToken ct = default)
        {
            _dbSet.Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<T?> firstOrDefault(Expression<Func<T, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _dbSet.FirstOrDefaultAsync(expression, ct) : _dbSet.AsNoTracking().FirstOrDefaultAsync(expression, ct));
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbSet.AsNoTracking().ToListAsync(ct);
        }

        public Task<int> UpdateAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _myContextClass.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
