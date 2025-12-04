using CinemaProject.BLL.ViewModels.Movie;
using CinemaProject.BLL.ViewModels.Person;
using CinemaProject.DAL.Entities;

namespace CinemaProject.BLL.Services.Interfaces
{
    public interface IPersonService
    {
        // public Task<List<PersonVM>> GetAllAsync(FilterMovie filterMovie, int currentPage, int pageSize);
        public Task<List<PersonInfoVM>> GetAllAsync();
        public Task CreateAsync(PersonVM createModel);
        public Task<PersonInfoVM> GetByIdAsync(int Id);
        public Task DeleteAsync(int id);
        public Task<PersonVM> UpdateAsync(PersonVM updateModel);
        public Task AddAward(int awardId, int personId, int year);
        public Task AddMovie(MoviePersonVM model);
    }
}
