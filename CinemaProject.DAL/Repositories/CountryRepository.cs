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
    public class CountryRepository : ICountryRepository
    {
        private readonly CinemaProjectDbContext _cinemaProjectDbContext;
        public CountryRepository(CinemaProjectDbContext cinemaProjectDbContext)
        {
              _cinemaProjectDbContext = cinemaProjectDbContext;
        }
        public async Task CreateAsync(Country createModel)
        {
            await _cinemaProjectDbContext.Countries.AddAsync(createModel);
        }

        public  async Task DeleteAsync(int id)
        {
            _cinemaProjectDbContext.Remove(await GetByIdAsync(id));
        }

        public async Task<IEnumerable<Country>> GetAllAsync()
        {
            return await _cinemaProjectDbContext.Countries.ToListAsync();
        }

        public async Task<Country> GetByIdAsync(int id)
        {
            return await _cinemaProjectDbContext.Countries.FindAsync(id);
        }

        public async Task UpdateAsync(Country updateModel)
        {
            var data = await GetByIdAsync(updateModel.Id);
            data.Name = updateModel.Name;
            data.ImageFile = updateModel.ImageFile; 

        }
    }
}
