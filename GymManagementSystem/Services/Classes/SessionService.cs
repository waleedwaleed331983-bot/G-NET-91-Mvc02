using AspNetCoreGeneratedDocument;
using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Session;

namespace GymManagementSystem.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;
        private readonly ITrainerRepsitory trainerRepsitory;

        public SessionService(ISessionRepository sessionRepository, IMapper mapper, ITrainerRepsitory trainerRepsitory)
        {
            _sessionRepository = sessionRepository;
            _mapper = mapper;
            this.trainerRepsitory = trainerRepsitory;
        }


        public async Task<IEnumerable<SessionViewModel>> GetAllSessions(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionDetailsViewModel?> GetSessionWithTrainerById(int id, CancellationToken ct)
        {
            var session = await _sessionRepository.GetSessionWithTrainerById(id, ct);
            if (session is null) return null;
            return _mapper.Map<SessionDetailsViewModel>(session);
        }
        public async Task<bool> CreateSessionAsync(CreateSessionViewModel sessionViewModel, CancellationToken ct = default)
        {
            var hasTrainer = await trainerRepsitory.firstOrDefault(t => t.Id == sessionViewModel.TrainerId, true, ct);
            if (hasTrainer == null)
            {
                return false;
            }
            var overlap = await _sessionRepository.firstOrDefault(s => s.TrainerId == sessionViewModel.TrainerId && s.StartDate < sessionViewModel.EndDate && s.EndDate > sessionViewModel.StartDate, ct: ct);
            if (overlap is not null) return false;


            var model = _mapper.Map<Session>(sessionViewModel);
            return await _sessionRepository.AddAsync(model, ct) > 0;

        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdate(int Id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.firstOrDefault(s => s.Id == Id && s.StartDate > DateTime.Now,  true, ct: ct);
            return session is null ? null : _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.firstOrDefault(s => s.Id == id, true, ct);
            if (session is null) return false;
            if (await _sessionRepository.AnyAsync(
                m => m.Description == model.Description && m.Id != id, ct))
                return false;
            if (await _sessionRepository.AnyAsync(
                m => m.TrainerId == model.TrainerId && m.Id != id, ct))
                return false;
            _mapper.Map(model, session);
            return await _sessionRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.firstOrDefault(s => s.Id == id && (s.StartDate> DateTime.Now || s.EndDate< DateTime.Now), true, ct);
            if (session is null) return false;
            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }
    }
}