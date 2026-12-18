using GymManagement.ViewModels;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface IAnalyticalServicess
    {
        public Task<AnalyticsViewModel> analyticsView(CancellationToken ct);
    }
}
