using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachementsService _attachementsService;

        public MemberService(IMemberRepository memberRepository,IMapper mapper,IMembershipRepository membershipRepository, IAttachementsService attachementsService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
            _attachementsService = attachementsService;
        }

   
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
            

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWIthPlanAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpComingMemberShipAsync(id, now, ct);

            if (member is null)
                return null;
            return _mapper.Map<MemberDetailsViewModel>(member);
        
 
        }

        private const string PhotosFolder = "MembersPhoto";

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);


            if (!isOldEnough)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;
            await using var photoInputStream = model.PhotoFile.OpenReadStream();
            var photo = await _attachementsService.UploadAsyn(photoInputStream,model.PhotoFile.FileName ,PhotosFolder,ct);
            if (string.IsNullOrEmpty(photo))
                return false;


            var member = _mapper.Map<Member>(model);
            member.Photo = photo;

            var result = await _memberRepository.AddAsync(member, ct) > 0;

            if (!result)
                _attachementsService.Delete(photo, PhotosFolder);
            return result;

        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id);

            if (member is null)
                return null;

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, true, ct);

            if (member is null)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id))
                return false;

             _mapper.Map(model,member);

            member.UpdatedAt = DateTime.UtcNow;

            var result = await _memberRepository.UpdateAsync(ct);

            return result > 0;
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, true, ct);

            if (member is null)
                return false;

            if (await _membershipRepository.AnyAsync(ms => ms.MemberId == id && ms.EndDate > DateTime.Now, ct))
                return false;

            var result = await _memberRepository.DeleteAsync(member, ct) > 0;

            if (result && member.Photo is not null)
                _attachementsService.Delete(member.Photo, PhotosFolder);
                return result;
        }

        public async Task<string?> CreateMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
          return  await _memberRepository.GetPhotoAsync(memberId, ct);
        }
    }
}
