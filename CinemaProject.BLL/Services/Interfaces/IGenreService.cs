using CinemaProject.BLL.ViewModels.Genre;
using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.Services.Interfaces
{
    public interface IGenreService
    {
        public Task CreateAsync(GenreVM createModel);
        public Task<GenreVM> GetByIdAsync(int id);
        public Task UpdateAsync(GenreVM updateModel);
        public Task DeleteAsync(int id);
        public Task<IEnumerable<GenreVM>> GetAllAsync();
    }
}
