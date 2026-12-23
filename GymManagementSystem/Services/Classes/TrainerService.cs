using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepsitory _trainerRepsitory;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepsitory trainerRepsitory, IMapper mapper)
        {
            _trainerRepsitory = trainerRepsitory;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepsitory.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerById(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepsitory.GetTrainerByIdAsync(id, ct);
            if (trainer is null) return null;
            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }
    }
}
