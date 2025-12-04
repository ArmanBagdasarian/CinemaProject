using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Entities.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        public Task CreateAsync(Movie createModel);
        public Task<Movie> GetByIdAsync(int id);
        public Task UpdateAsync(Movie updateModel);
        public Task DeleteAsync(int id);
        public IQueryable<Movie> GetAllAsync(FilterMovie filterMovie);
        public Task<IEnumerable<Movie>> GetAllAsync();
    }
}
