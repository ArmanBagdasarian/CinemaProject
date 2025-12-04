using CinemaProject.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Repositories.Interfaces
{
    public interface IAwardRepository
    {
        public Task CreateTypeAsync(AwardType createTypeModel);
        public Task CreateAsync(Award createModel);
        public Task<AwardType> GetByIdAsync(int id);
        public Task UpdateAsync(AwardType updateModel);
        public Task DeleteAsync(int id);
        public Task<IEnumerable<AwardType>> GetAllAsync();
    }
}
