using AutoMapper;
using AutoMapper.Execution;
using GymManagement.ViewModels.SessionViewModels;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Classes;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Interfaces;

namespace MVCDemo03.Services.Classes
{
    public class SessionServices : ISessionServicess
    {
        private readonly IGenericRepository<Session> sessionRepo;
        private readonly IMapper mapper;
        private readonly ITrainerRepositories trainerRepo;

        public SessionServices(IGenericRepository<Session> SessionRepo,IMapper mapper ,ITrainerRepositories trainerRepo)
                {
            sessionRepo = SessionRepo;
            sessionRepo = SessionRepo;
            this.mapper = mapper;
            this.trainerRepo = trainerRepo;
        }


        public async Task<IEnumerable< SessionViewModel>> GetAllSessionAsync(CancellationToken ct)
        {
            var session = await sessionRepo.GetAllAsync(ct);
            var sessionVM = mapper.Map<IEnumerable<SessionViewModel>>(session);
            return sessionVM;
        }
        public async Task<bool?> AddSessionAsync(CreateSessionViewModel model, CancellationToken ct)
        {
            if (model.StartDate.Date < DateTime.Today || model.EndDate <= model.StartDate) return false;
            if (model.Capacity < 1 || model.Capacity > 25) return false;
            if (!await trainerRepo.CheckAnyAsync(t => t.Id == model.TrainerId, ct))
                return false;

                
            var session = mapper.Map<Session>(model);
            var result = await sessionRepo.AddAsync(session, ct) > 0;
            return result;
        }

        public async Task<SessionViewModel> DetailsSession( int id , CancellationToken ct)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return null;
           var sessionVM= mapper.Map<SessionViewModel>(session);
            return sessionVM;

        }

        public async Task<UpdateSessionViewModel> UpdateSessionAsync(int id, CancellationToken ct)
        {
            var Session = await sessionRepo.GetByIdAsync(id, ct);
            if (Session is null) return null;
            var SessionVM = mapper.Map<UpdateSessionViewModel>(Session);
            return SessionVM;
        }

        public async Task<bool> UpdateSessionToAsync(int id, UpdateSessionViewModel Update, CancellationToken ct)
        {
            var session = await sessionRepo.GetFirstOrDefaultAsync(s => s.Id == id);
            if (session is null) return false;
            if (await sessionRepo.CheckAnyAsync(M=>M.Id == Update.TrainerId)) return false;
            var result = mapper.Map<Session>(Update);
            await sessionRepo.UpdateAsync(session);
            return true ;
            

        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var DeleteSession = await sessionRepo.GetByIdAsync( id, ct);
            if (DeleteSession is null) return false;
            var falg = await sessionRepo.CheckAnyAsync(S => S.Id == id && S.EndDate <= DateTime.Now&&S.EndDate>DateTime.Now, ct);
            if (falg) return false;
            return await sessionRepo.DeleteAsync(DeleteSession, ct) > 0;

        }
    }
}
