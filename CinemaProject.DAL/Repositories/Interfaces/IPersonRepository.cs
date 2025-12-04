using CinemaProject.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Repositories.Interfaces
{
    public interface IPersonRepository
    {
        public Task CreateAsync(Person createModel);
        public Task<Person> GetByIdAsync(int id);
        public Task UpdateAsync(Person updateModel);
        public Task DeleteAsync(int id);
        public Task<IEnumerable<Person>> GetAllAsync();
    }
}
