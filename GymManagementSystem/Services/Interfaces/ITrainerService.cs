using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<TrainerDetailsViewModel?> GetTrainerById(int id, CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel trainerViewModel, CancellationToken ct = default);
        Task<UpdateTrainerViewModel?> GetTrainerToUpdate(int memberId, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default);
        Task<bool> RemoveAsync(int id, CancellationToken ct = default);
    }
}
