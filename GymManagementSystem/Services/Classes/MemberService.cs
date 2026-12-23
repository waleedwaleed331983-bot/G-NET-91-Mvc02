using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper mapper;
        private readonly IMemberShipRepository memberShipRepository;

        public MemberService(IMemberRepository memberRepository, IMapper mapper, IMemberShipRepository memberShipRepository)
        {
            _memberRepository = memberRepository;
            this.mapper = mapper;
            this.memberShipRepository = memberShipRepository;
        }

        

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members =  await _memberRepository.GetAllMembersAsync(ct);
            //var memberViewModels = members.Select(m => new MemberViewModel
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender = m.Gender.ToString()
            //});
            return mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberWithActiveOrUpcomingMemberShipById(memberId, ct);
            if(member == null)
            {
                return null;
            }
            //return new MemberDetailsViewModel 
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DOB = member.DateOfBirth.ToString("yyyy-MM-dd"),
            //    Address = $"{member.Address.BuildingNumber} - {member.Address.City} - {member.Address.Country}",
            //    PlanName = member.MemberShips.FirstOrDefault()?.Plan.Name,
            //    MemberShipStatus = member.MemberShips.FirstOrDefault()?.StartDate > DateTime.UtcNow ? "Upcoming" : "Active",
            //    PlaMemberShipStartDate = member.MemberShips.FirstOrDefault()?.StartDate.ToString(),
            //    PlaMemberShipEndDate = member.MemberShips.FirstOrDefault()?.EndDate.ToString(),
            //};
            return mapper.Map<MemberDetailsViewModel>(member);
        }
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel viewModel, CancellationToken ct = default)
        {
            var isOld = viewModel.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if(!isOld)
            {
                return false;
            }   
            var isEmailExistOrPhone = await _memberRepository.AnyAsync(m => m.Email == viewModel.Email || m.Phone == viewModel.Phone, ct);
            if (isEmailExistOrPhone) return false;
            var model = mapper.Map<Member>(viewModel);
            return await _memberRepository.AddAsync(model) > 0;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.firstOrDefault(m => m.Id == memberId, ct: ct);
            return member is null ? null : mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.firstOrDefault(m => m.Id == id, true ,ct: ct);
            if (member is null) return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != m.Id)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != m.Id)) return false;

            mapper.Map<UpdateMemberViewModel, Member>(model, member);

            return await _memberRepository.UpdateAsync(ct) > 0;

        }

        public async Task<bool> RemoveAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.firstOrDefault(m => m.Id == id, true, ct);
            if (member is null) return false;
            var HasActiveMemberShip = await memberShipRepository.AnyAsync(m => m.Id == id && m.EndDate > DateTime.UtcNow, ct);
            if (HasActiveMemberShip) return false;


            return await _memberRepository.DeleteAsync(member, ct);

        }
    }   
}
