using CinemaProject.BLL.ViewModels.Country;
using CinemaProject.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.Services.Interfaces
{
    public interface ICountryService
    {
        public Task CreateAsync(CountryVM createModel);
        public Task<CountryVM> GetByIdAsync(int id);
        public Task<CountryVM> UpdateAsync(CountryVM updateModel);
        public Task DeleteAsync(int id);
        public Task<IEnumerable<CountryVM>> GetAllAsync();
    }
}
