using AutoMapper;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Trainers;

namespace MVCDemo03.Services.Classes
{
    public class TrainerServicess : ITrainerServicess
    {
        
        private readonly ITrainerRepositories trainerRepo;
        private readonly IMapper mapper;

        public TrainerServicess(ITrainerRepositories trainerRepo , IMapper mapper)
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel?>> GetTrainersAsync(CancellationToken ct = default)
        {
         var Trainer =await trainerRepo.GetTrainerAsync(ct);
            var TrainerVM= mapper.Map<IEnumerable<TrainerViewModel>>(Trainer);
            return TrainerVM;

        }
        public async Task<bool?> AddAsync(CreateTrainerViewModel trainer, CancellationToken ct = default)
        {
         if(await trainerRepo.CheckAnyAsync(t => t.Email == trainer.Email, ct))return false;
            if(await trainerRepo.CheckAnyAsync(t => t.Phone == trainer.Phone, ct)) return false;
            var Trainer = mapper.Map<Trainer>(trainer);
            var result = await trainerRepo.AddTrainerAsync(Trainer, ct) > 0;
            return result;

        }

        public async Task<TrainerViewModel> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetTrainerByIdAsync(id, ct);
            if(trainer is null) return null;
            var trainerVM = mapper.Map<TrainerViewModel>(trainer);
            return trainerVM;
        }

        public async Task<bool> GetToUpdateAsync(TrainerToUpdateViewModel updateMember, int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetTrainerByIdAsync(id, ct);
            if (trainer is null) return false;
            if (await trainerRepo.CheckAnyAsync(t => t.Email == updateMember.Email && t.Id != id, ct)) return false;
            if (await trainerRepo.CheckAnyAsync(t => t.Phone == updateMember.Phone && t.Id != id, ct)) return false;
            // Update Trainer => Trainer 
            mapper.Map(updateMember, trainer);
            return await trainerRepo.UpdateAsync(ct) > 0;

        }

        public async Task<TrainerToUpdateViewModel?> GetToUpdateViewModelAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetTrainerByIdAsync(id, ct);
            if (trainer is null) return null;
            var trainerVM = mapper.Map<TrainerToUpdateViewModel>(trainer);
            return trainerVM;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var DeleteTrainer = await trainerRepo.GetFirstOrDefaultAsync(t => t.Id == id, ct);
            if (DeleteTrainer is null) return false;
            return await trainerRepo.DeleteAsync(DeleteTrainer, ct) > 0;
        }
    }
}
