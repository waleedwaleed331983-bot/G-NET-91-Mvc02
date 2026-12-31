using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IGenericRepo<T> where T: BaseEntity
    {
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
        Task<T?> firstOrDefault(Expression<Func<T, bool>> expression, bool tracking = false, CancellationToken ct = default);
        Task<int> AddAsync(T entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(T entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<T, bool>> expression, CancellationToken ct = default);
    }
}
