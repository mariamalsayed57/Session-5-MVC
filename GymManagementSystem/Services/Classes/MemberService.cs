
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.Views.Member;
using GymManagementSystem.ViewModel.Members;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(
            IMemberRepository memberRepository,
            IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(
            int memberId,
            CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            var member = await _memberRepository
                .GetMemberWithCurrentOrUpcomingMembershipAsync(
                    memberId, now, ct);

            if (member is null)
                return null;

            var viewModel =
                _mapper.Map<MemberDetailsViewModel>(member);

            var membership = member.MemberShips.FirstOrDefault();

            if (membership is not null)
                viewModel.MembershipStatus = membership.status;

            return viewModel;
        }

        public async Task<bool> CreateMemberAsync(
            CreateMemberViewModel model,
            CancellationToken ct = default)
        {
            var exists = await _memberRepository.FirstOrDefaultAsync(
                m => m.Email == model.Email || m.Phone == model.Phone,
                ct: ct);

            if (exists is not null)
                return false;

            var member = _mapper.Map<Member>(model);

            try
            {
                await _memberRepository.AddAsync(member, ct);
            }
            catch (DbUpdateException)
            {
                return false;
            }

            return true;
        }
    }
}
