using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class SessionRepository : GenericRepo<Session> ,  ISessionRepository
    {
        public SessionRepository(MyContextClass myContextClass):base(myContextClass)
        {

        }

        public async Task<Session?> GetSessionWithTrainerById(int id, CancellationToken ct = default)
        {
            var session = await _myContextClass.Sessions
                .Include(s => s.Trainer).FirstOrDefaultAsync(s => s.Id == id, ct);
            return session;
        }
    }
}
