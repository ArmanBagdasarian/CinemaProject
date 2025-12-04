using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.Genre;
using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories.Interfaces;

namespace CinemaProject.BLL.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;
        private readonly IUnitOfWork _unitOfWork;
        public GenreService(IGenreRepository genreRepository, IUnitOfWork unitOfWork)
        {
            _genreRepository = genreRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task CreateAsync(GenreVM model)
        {
            Genre  createModel = new Genre
            {
                Name =  model.Name,
            };
            await _genreRepository.CreateAsync(createModel);
            await _unitOfWork.Save();
        }

        public async Task DeleteAsync(int id)
        {
           await _genreRepository.DeleteAsync(id);
            await _unitOfWork.Save();
        }

        public async Task<IEnumerable<GenreVM>> GetAllAsync()
        {
            var data = await _genreRepository.GetAllAsync();
            return data.Select(g => new GenreVM
            {
                Id = g.Id,
                Name = g.Name,
            }).ToList();
        }

        public async Task<GenreVM> GetByIdAsync(int id)
        {
            var data = await _genreRepository.GetByIdAsync(id);
            GenreVM genreInfo = new GenreVM
            {
                Id = data.Id,
                Name = data.Name,
            };
            return genreInfo;
        }

        public async Task UpdateAsync(GenreVM updateModel)
        {
            var data = await _genreRepository.GetByIdAsync(updateModel.Id);
            data.Name = updateModel.Name;
            await _genreRepository.UpdateAsync(data);
            await _unitOfWork.Save();
        }
    }
}
