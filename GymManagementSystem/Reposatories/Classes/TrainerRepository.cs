
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Reposatories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(
            CancellationToken ct = default)
        {
            return await _dbContext.Trainers
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Trainer?> GetByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            return await _dbContext.Trainers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id, ct);
        }

        public async Task AddAsync(
            Trainer trainer,
            CancellationToken ct = default)
        {
            await _dbContext.Trainers.AddAsync(trainer, ct);
        }

        public Task<int> SaveChangesAsync(
            CancellationToken ct = default)
        {
            return _dbContext.SaveChangesAsync(ct);
        }
    }
}
