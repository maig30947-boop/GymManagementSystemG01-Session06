using AutoMapper;
using GymManagementSystemG01.Entities;
using GymManagementSystemG01.Repositories.Interfaces;
using GymManagementSystemG01.Services.Interfaces;
using GymManagementSystemG01.ViewModels.Members;

namespace GymManagementSystemG01.Services.Classes
{
    public class MemberService : IMemberService
    {
        private const string PhotosFolder = "MembersPictures";

        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IMemberRepository memberRepository, IMembershipRepository membershipRepository, IMapper mapper, IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);

            if (!IsOldEnough)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;

            await using var photoStream = model.PhotoFile.OpenReadStream();

            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, ct);

            if (photo is null)
                return false;

            var member = _mapper.Map<Member>(model);

            member.Photo = photo;

            var result = await _memberRepository.AddAsync(member, ct) > 0;

            if (!result)
                _attachmentService.Delete(photo, PhotosFolder);

            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            var viewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return viewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);

            if (member is null) return null;

            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);

            var membership = member.Memberships.FirstOrDefault();

            if (membership is not null)
                viewModel.MembershipStatus = membership.Status;

            return viewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);

            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _memberRepository.GetPhotoAsync(memberId, ct);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);

            if (member is null) return false;

            var now = DateTime.Now;

            if (await _membershipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > now, ct))
                return false;

            var photo = member.Photo;

            var result = await _memberRepository.DeleteAsync(member, ct) > 0;

            if (result && !string.IsNullOrEmpty(photo))
                _attachmentService.Delete(photo, PhotosFolder);

            return result;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);

            if (member is null) return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct))
                return false;

            _mapper.Map(model, member);

            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }
}