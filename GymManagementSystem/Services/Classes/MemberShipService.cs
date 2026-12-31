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
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MemberShipService(IMemberShipRepository memberShipRepository, IMapper mapper, IMemberRepository memberRepository, IPlanRepository planRepository)
        {
            _memberShipRepository = memberShipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public async Task<bool> CancelMemberShipAsync(int memnerId, CancellationToken ct = default)
        {
            var memberShip = await _memberShipRepository.firstOrDefault(ms => ms.MemberId == memnerId && ms.EndDate > DateTime.Now);
            if (memberShip is null) return false;
            if(memberShip.StartDate > DateTime.Now)
            {
                return await _memberShipRepository.DeleteAsync(memberShip, ct) > 0;
            }
            else
            {
                memberShip.EndDate = DateTime.Now;
                memberShip.UpdatedAt = DateTime.Now;
                return await _memberShipRepository.UpdateAsync(ct) > 0;
            }
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct)) return false;
            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;

            var startDate = model.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date) return false;

            var latestEndDate = await _memberShipRepository.GetLatestEndDateAsync(model.MemberId, DateTime.Now, ct);
            if(latestEndDate.HasValue && startDate < latestEndDate.Value)
            {
                startDate = latestEndDate.Value;
            }

            var memberShip = new MemberShip
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await _memberShipRepository.AddAsync(memberShip, ct) > 0; 

        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipWithPlanAndMembers(CancellationToken ct = default)
        {
            var memberShips = await _memberShipRepository.GetAllMemberShipWithPlanAndMembers(ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllPlansAsync(p=>true,ct);

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
