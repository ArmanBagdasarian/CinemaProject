using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.Award;
using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories.Interfaces;

namespace CinemaProject.BLL.Services
{
    public class AwardService : IAwardService
    {
        private readonly IAwardRepository _awardRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AwardService(IAwardRepository awardRepository, IUnitOfWork unitOfWork)
        {
            _awardRepository = awardRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateTypeAsync(AwardTypeVM model)
        {
            AwardType createTypeModel = new AwardType
            {
                Name = model.Name,
                Description = model.Description,
                ImageFile = model.ImageFile,
            };

            await _awardRepository.CreateTypeAsync(createTypeModel);
            await _unitOfWork.Save();
        }

        public async Task DeleteTypeAsync(int id)
        {
            await _awardRepository.DeleteAsync(id);
            await _unitOfWork.Save();
        }

        public async Task<IEnumerable<AwardTypeVM>> GetAllTypeAsync()
        {
            var data = await _awardRepository.GetAllAsync();
            return data.Select(d => new AwardTypeVM
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                ImageFile = d.ImageFile
            }).ToList();
        }

        public async Task<AwardTypeVM> GetTypeByIdAsync(int id)
        {
            var data = await _awardRepository.GetByIdAsync(id);
            return new AwardTypeVM
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description,
                ImageFile = data.ImageFile
            };
        }

        public async Task<AwardTypeVM> UpdateTypeAsync(AwardTypeVM updateModel)
        {
            var data = await _awardRepository.GetByIdAsync(updateModel.Id);
            data.Name = updateModel.Name;
            data.Description = updateModel.Description;
            data.ImageFile = updateModel.ImageFile == null ? data.ImageFile : updateModel.ImageFile ;
            await _awardRepository.UpdateAsync(data);
            await _unitOfWork.Save();
            return updateModel;
        }
    }
}
