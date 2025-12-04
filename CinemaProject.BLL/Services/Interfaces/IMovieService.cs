using CinemaProject.BLL.ViewModels.Movie;
using CinemaProject.DAL.Entities.Filter;

namespace CinemaProject.BLL.Services.Interfaces
{
    public interface IMovieService
    {
        public Task<List<MovieInfoVM>> GetAllAsync(FilterMovie filterMovie,int currentPage, int pageSize);
        public Task<List<MovieInfoVM>> GetAllAsync();
        public Task CreateAsync(MovieVM createModel);
        public Task<MovieInfoVM> GetByIdAsync(int Id);
        public Task DeleteAsync(int id);
        public Task<MovieVM> UpdateAsync(MovieVM updateModel);
        public Task AddPerson(MoviePersonVM model);
        public Task AddAward(int awardId, int movieId, int year);
    }
}
