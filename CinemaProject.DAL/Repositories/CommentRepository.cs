using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CinemaProject.DAL.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly CinemaProjectDbContext _cinemaProjectDbContext;
        public CommentRepository(CinemaProjectDbContext cinemaProjectDbContext)
        {
            _cinemaProjectDbContext = cinemaProjectDbContext;
        }
        public async Task CreateAsync(Comment createModel)
        {
            await _cinemaProjectDbContext.AddAsync(createModel);
        }

        public async Task DeleteAsync(int id)
        {
            var data = await GetByIdAsync(id);
            _cinemaProjectDbContext.Remove(data);
        }

        public async Task<IEnumerable<Comment>> GetAllAsync()
        {
            return await _cinemaProjectDbContext.Comments.ToListAsync();
        }

        public async Task<Comment> GetByIdAsync(int id)
        {
            return await _cinemaProjectDbContext.Comments.FindAsync(id);
        }

        public async Task UpdateAsync(Comment updateModel)
        {
            var data = await GetByIdAsync(updateModel.Id);
            data.Description = updateModel.Description;
            data.DateOfCommentUpdate = DateTime.UtcNow; 
        }
    }
}
