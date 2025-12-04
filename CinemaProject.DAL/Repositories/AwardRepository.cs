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
    public class AwardRepository : IAwardRepository
    {
        private readonly CinemaProjectDbContext _cinemaProjectDbContext;
        public AwardRepository(CinemaProjectDbContext cinemaProjectDbContext)
        {
                _cinemaProjectDbContext = cinemaProjectDbContext;   
        }
        public async Task CreateTypeAsync(AwardType createTypeModel)
        {
            await _cinemaProjectDbContext.AwardsType.AddAsync(createTypeModel); 
        }
        public async Task CreateAsync(Award createModel)
        {
            await _cinemaProjectDbContext.Awards.AddAsync(createModel);
        }

        public async Task DeleteAsync(int id)
        {
            _cinemaProjectDbContext.Remove(await GetByIdAsync(id));
        }

        public async Task<IEnumerable<AwardType>> GetAllAsync()
        {
            return await _cinemaProjectDbContext.AwardsType.ToListAsync();
        }

        public async Task<AwardType> GetByIdAsync(int id)
        {
            return await _cinemaProjectDbContext.AwardsType.FindAsync(id);
        }

        public async Task UpdateAsync(AwardType updateModel)
        {
            var data = await GetByIdAsync(updateModel.Id);
            data.Name = updateModel.Name;
            data.Description = updateModel.Description;
            data.ImageFile = updateModel.ImageFile;
        }
    }
}
