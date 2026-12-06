using GymManagementSystem.Entities;

namespace GymManagementSystem.Reposatories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(
            CancellationToken ct = default);

        Task<Trainer?> GetByIdAsync(
            int id,
            CancellationToken ct = default);

        Task AddAsync(
            Trainer trainer,
            CancellationToken ct = default);

        Task<int> SaveChangesAsync(
            CancellationToken ct = default);
    }
}