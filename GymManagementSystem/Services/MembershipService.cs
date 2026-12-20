using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.MembershipViewModels;

namespace GymManagementSystem.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository,IMemberRepository memberRepository,IPlanRepository planRepository, IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }


        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GeyAllMembershipsWithPlanAndMemberAsync(ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(p => p.IsActive == true, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
        public async Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<bool> CreateMembersipAsync(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId))
                return false;
            var plan = await _planRepository.GetByIdAsync(model.PlanId, ct);

            if (plan is null || !plan.IsActive)
                return false;

            if (model.StartDate.Date < DateTime.Today)
                return false;

            var latestEndDate = await _membershipRepository.GetLatestMembershipEndDate(model.MemberId, ct);

            if (latestEndDate.HasValue && model.StartDate < latestEndDate)
            {
                model.StartDate = latestEndDate.Value;
            }

            var membershipToCreate = new Membership()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = model.StartDate,
                EndDate = model.StartDate.AddDays(plan.DurationDays)

            };
            return await _membershipRepository.AddAsync(membershipToCreate, ct) > 0;
            }

        public async Task<bool> CancelMembersShipAsync(int id, CancellationToken ct)
        {
            var membership = await _membershipRepository.FirstOrDefault(ms => ms.Id == id && ms.EndDate > DateTime.UtcNow, tracking: true,ct: ct);
            if (membership is null)
                return false;

            if (membership.StartDate > DateTime.UtcNow)
                return await _membershipRepository.DeleteAsync(membership, ct)>0;

            else
            {
                membership.EndDate = DateTime.UtcNow;
                membership.UpdatedAt = DateTime.UtcNow;

                return await _membershipRepository.UpdateAsync(ct) > 0;
            }

        }





    }
}

