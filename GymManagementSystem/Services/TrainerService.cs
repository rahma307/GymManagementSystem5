using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository,IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);

        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {

            var trainer = await _trainerRepository.GetByIdAsync(id, ct);

            if (trainer is null)
                return null;

            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);


            if (!isOldEnough)
                return false;

            if (await _trainerRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;

            if (await _trainerRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);

            trainer.HireDate = DateTime.Today;

            var result = await _trainerRepository.AddAsync(trainer, ct);

            return result > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefault(m => m.Id == id);

            if (trainer is null)
                return null;

            return _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefault(m => m.Id == id, true, ct);

            if (trainer is null)
                return false;

            if (await _trainerRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return false;

            if (await _trainerRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct))
                return false;

            _mapper.Map(model, trainer);

            trainer.UpdatedAt = DateTime.UtcNow;

            var result = await _trainerRepository.UpdateAsync(ct);

            return result > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            var member = await _trainerRepository.FirstOrDefault(m => m.Id == id, true, ct);

            if (member is null)
                return false;

            if (await _trainerRepository.HasFutureSessionsAsync(id, ct))
                return false;

            var result = await _trainerRepository.DeleteAsync(member, ct);

            return result > 0;
        }

    }
}
