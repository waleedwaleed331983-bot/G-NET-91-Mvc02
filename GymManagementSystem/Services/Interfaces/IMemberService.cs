using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Member;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int memberId, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel viewModel, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdate(int memberId, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);

        Task<bool> RemoveAsync(int id, CancellationToken ct = default);
    }
}
