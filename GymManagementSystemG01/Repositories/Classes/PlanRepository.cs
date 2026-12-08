using GymManagementSystemG01.Contexts;
using GymManagementSystemG01.Entities;
using GymManagementSystemG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG01.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}