using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.Country;
using CinemaProject.BLL.ViewModels.Genre;
using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories;
using CinemaProject.DAL.Repositories.Interfaces;

namespace CinemaProject.BLL.Services
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _countryRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CountryService(ICountryRepository countryRepository, IUnitOfWork unitOfWork)
        {
            _countryRepository = countryRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task CreateAsync(CountryVM model)
        {
            Country createModel = new Country
            {
                Id = model.Id,
                Name = model.Name,
                ImageFile = model.ImageFile
                
            };
            await _countryRepository.CreateAsync(createModel);
            await _unitOfWork.Save();

        }

        public async Task DeleteAsync(int id)
        {
            await _countryRepository.DeleteAsync(id);
            await _unitOfWork.Save();
        }

        public async Task<IEnumerable<CountryVM>> GetAllAsync()
        {
            var data = await _countryRepository.GetAllAsync();
            return data.Select(g => new CountryVM
            {
                Id = g.Id,
                Name = g.Name,
                ImageFile = g.ImageFile,
            }).ToList();
        }

        public async Task<CountryVM> GetByIdAsync(int id)
        {
            var data = await _countryRepository.GetByIdAsync(id);
            CountryVM countryInfo = new CountryVM
            {
                Id = data.Id,
                Name = data.Name,
                ImageFile = data.ImageFile
            };
            return countryInfo;
        }

        public async Task<CountryVM> UpdateAsync(CountryVM updateModel)
        {
            var data = await _countryRepository.GetByIdAsync(updateModel.Id);
            data.Name = updateModel.Name;
            data.ImageFile = updateModel.ImageFile;
            await _countryRepository.UpdateAsync(data);
            await _unitOfWork.Save();
            return updateModel;
             
        }
    }
}
