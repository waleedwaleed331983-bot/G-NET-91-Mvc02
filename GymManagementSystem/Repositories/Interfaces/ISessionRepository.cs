using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface ISessionRepository: IGenericRepo<Session>
    {
        Task<Session?> GetSessionWithTrainerById(int id, CancellationToken ct = default);
        
    }
}
