using GymManagementSystem.Views.Trainer;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(
            CancellationToken ct = default);

        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(
            int trainerId,
            CancellationToken ct = default);

        Task CreateTrainerAsync(
            TrainerFormViewModel model,
            CancellationToken ct = default);
    }
}