using CinemaProject.DAL.Entities;

namespace CinemaProject.DAL.Repositories.Interfaces
{
    public interface IUserRepository
    {
        public Task<User> GetByIdAsync(int id);
        public Task UpdateAsync(User updateModel);
        public Task DeleteAsync(int id);
        public Task<IEnumerable<User>> GetAllAsync();
    }
}
