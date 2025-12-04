using CinemaProject.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Repositories.Interfaces
{
    public interface IGenreRepository
    {
        public Task CreateAsync(Genre createModel);
        public Task<Genre> GetByIdAsync(int id);
        public Task UpdateAsync(Genre updateModel);
        public Task DeleteAsync(int id);
        public Task<IEnumerable<Genre>> GetAllAsync();
    }
}
