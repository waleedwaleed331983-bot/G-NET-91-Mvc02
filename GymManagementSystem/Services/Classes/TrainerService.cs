using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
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
        private readonly ISessionRepository _sessionRepository;

        public TrainerService(ITrainerRepsitory trainerRepsitory, IMapper mapper, ISessionRepository sessionRepository)
        {
            _trainerRepsitory = trainerRepsitory;
            _mapper = mapper;
            _sessionRepository = sessionRepository;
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
        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel trainer, CancellationToken ct = default)
        {
            var isOld = trainer.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOld) return false;
            var isEmailExistOrPhone = await _trainerRepsitory.AnyAsync(m => m.Email == trainer.Email || m.Phone == trainer.Phone, ct);
            if (isEmailExistOrPhone) return false;
            var model = _mapper.Map<Trainer>(trainer);
            return await _trainerRepsitory.AddAsync(model) > 0;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdate(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepsitory.firstOrDefault(t => t.Id == trainerId, ct: ct);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepsitory.firstOrDefault(t => t.Id == id, true, ct);
            if (trainer is null) return false;
            if (await _trainerRepsitory.AnyAsync(
                m => m.Email == model.Email && m.Id != id, ct))
                return false;

            if (await _trainerRepsitory.AnyAsync(
                m => m.Phone == model.Phone && m.Id != id, ct))
                return false;
            _mapper.Map(model, trainer);
            return await _trainerRepsitory.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepsitory.firstOrDefault(t => t.Id == id, true, ct);
            if (trainer is null) return false;
            var hasAnySession = await _sessionRepository.AnyAsync(s => s.Id == id && s.EndDate > DateTime.UtcNow || s.Id == id && s.StartDate > DateTime.UtcNow);
            if (hasAnySession) return false;
            return await _trainerRepsitory.DeleteAsync(trainer, ct);
        }
    }
}
