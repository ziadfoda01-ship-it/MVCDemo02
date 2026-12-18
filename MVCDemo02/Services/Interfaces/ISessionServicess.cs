using GymManagement.ViewModels.SessionViewModels;

namespace MVCDemo03.Services.Interfaces
{
    public interface ISessionServicess
    {
        Task<IEnumerable< SessionViewModel>> GetAllSessionAsync(CancellationToken ct);
        Task<bool?> AddSessionAsync(CreateSessionViewModel model, CancellationToken ct);
        Task<SessionViewModel> DetailsSession(int id, CancellationToken ct);
        Task<UpdateSessionViewModel> UpdateSessionAsync(int id, CancellationToken ct);
        Task<bool> UpdateSessionToAsync(int id, UpdateSessionViewModel Update, CancellationToken ct);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
