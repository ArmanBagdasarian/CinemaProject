using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Repositories
{
    public class GenreRepository : IGenreRepository
    { private readonly CinemaProjectDbContext _cinemaProjectDbContext;
        public GenreRepository(CinemaProjectDbContext cinemaProjectDbContext)
        {
          _cinemaProjectDbContext = cinemaProjectDbContext;
        }
        public async Task CreateAsync(Genre createModel)
        {
            await  _cinemaProjectDbContext.AddAsync(createModel);
        }

        public async Task DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);
            _cinemaProjectDbContext.Genres.Remove(result);
        }

        public async Task<IEnumerable<Genre>> GetAllAsync()
        {
            return await _cinemaProjectDbContext.Genres.ToListAsync();
        }

        public async Task<Genre> GetByIdAsync(int id)
        {
            return await _cinemaProjectDbContext.Genres.FindAsync(id);
        }

        public async Task UpdateAsync(Genre updateModel)
        {
            var data = await GetByIdAsync(updateModel.Id);
            data.Name = updateModel.Name;
        }
    }
}
