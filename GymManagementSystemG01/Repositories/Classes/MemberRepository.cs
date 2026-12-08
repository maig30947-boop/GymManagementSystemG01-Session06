using GymManagementSystemG01.Contexts;
using GymManagementSystemG01.Entities;
using GymManagementSystemG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG01.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.Memberships.Where(mp => mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1))
                .ThenInclude(mp => mp.Plan)
                .FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _set.AsNoTracking()
                .Where(m => m.Id == memberId)
                .Select(m => m.Photo)
                .FirstOrDefaultAsync(ct);
        }
    }
}