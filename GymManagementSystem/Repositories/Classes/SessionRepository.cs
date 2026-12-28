using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class SessionRepository : ISessionRepository
    {
        private readonly MyContextClass _myContextClass;

        public SessionRepository(MyContextClass myContextClass)
        {
            _myContextClass = myContextClass;
        }

        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> expression, CancellationToken cancellationToken = default)
        {
            return await _myContextClass.Sessions.AnyAsync(expression, cancellationToken);
        }
    }
}
