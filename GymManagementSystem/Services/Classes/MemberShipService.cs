using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberShip;

namespace GymManagementSystem.Services.Classes
{
    public class MemberShipService:IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        public MemberShipService(IMemberShipRepository memberShipRepository, IMapper mapper)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipWithPlanAndMembers(CancellationToken ct = default)
        {
            var memberShips = await _memberShipRepository.GetAllMemberShipWithPlanAndMembers(ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);
        }
    }
}
