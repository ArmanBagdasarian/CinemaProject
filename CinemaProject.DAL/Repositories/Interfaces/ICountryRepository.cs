using CinemaProject.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Repositories.Interfaces
{
    public interface ICountryRepository
    {
        public Task CreateAsync(Country createModel);
        public Task<Country> GetByIdAsync(int id);
        public Task UpdateAsync(Country updateModel);
        public Task DeleteAsync(int id);
        public Task<IEnumerable<Country>> GetAllAsync();
    }
}
