
using GymManagementSystem.Views.Member;
using GymManagementSystem.ViewModel.Members;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(
            int memberId,
            CancellationToken ct = default);

        Task<bool> CreateMemberAsync(
            CreateMemberViewModel model,
            CancellationToken ct = default);
    }
}
