using CinemaProject.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Repositories.Interfaces
{
    public interface ICommentRepository
    {
        public Task CreateAsync(Comment createModel);
        public Task<Comment> GetByIdAsync(int id);
        public Task UpdateAsync(Comment updateModel);
        public Task DeleteAsync(int id);
        public Task<IEnumerable<Comment>> GetAllAsync();
    }
}
