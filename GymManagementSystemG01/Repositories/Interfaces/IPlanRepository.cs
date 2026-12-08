using GymManagementSystemG01.Entities;

namespace GymManagementSystemG01.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);

        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct);
    }
}