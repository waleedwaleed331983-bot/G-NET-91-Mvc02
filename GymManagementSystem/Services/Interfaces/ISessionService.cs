using GymManagementSystem.ViewModels.Session;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessions(CancellationToken ct = default);
        Task<SessionDetailsViewModel?> GetSessionWithTrainerById(int id, CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel sessionViewModel, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionToUpdate(int Id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<bool> RemoveAsync(int id, CancellationToken ct = default);


    }
}
