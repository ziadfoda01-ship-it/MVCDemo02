using MVCDemo03.Entities;
using MVCDemo03.ViewModels.Trainers;

namespace MVCDemo03.Services.Interfaces
{
    public interface ITrainerServicess
    {
        Task<IEnumerable<TrainerViewModel?>> GetTrainersAsync(CancellationToken ct = default);
        Task<bool?> AddAsync(CreateTrainerViewModel trainer, CancellationToken ct = default);
        Task <TrainerViewModel> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        Task<bool> GetToUpdateAsync(TrainerToUpdateViewModel updateMember ,int id, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel?> GetToUpdateViewModelAsync(int id, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);     

    }
}
