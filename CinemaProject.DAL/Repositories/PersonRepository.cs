using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CinemaProject.DAL.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly CinemaProjectDbContext _cinemaProjectDbContext;

        public PersonRepository(CinemaProjectDbContext cinemaProjectDbContext)
        {
            _cinemaProjectDbContext = cinemaProjectDbContext;
        }
        public async Task CreateAsync(Person createModel)
        {
            await _cinemaProjectDbContext.AddAsync(createModel);
        }

        public async Task DeleteAsync(int id)
        {
            var data = await GetByIdAsync(id);
            _cinemaProjectDbContext.Remove(data);
        }

        public async Task<IEnumerable<Person>> GetAllAsync()
        {
            return await _cinemaProjectDbContext.People.Include(c => c.CountryOfBirth).ToListAsync();
        }

        public async Task<Person> GetByIdAsync(int id)
        {
            var data = await _cinemaProjectDbContext.People.Include(mp => mp.MoviePeople).ThenInclude(m => m.Movie).Include(a => a.Awards).ThenInclude(at => at.AwardType).Include(c => c.CountryOfBirth).FirstOrDefaultAsync(fd => fd.Id == id);
            if (data == null)
            {
                return null;
            }
            return data;
        }

        public async Task UpdateAsync(Person updateModel)
        {
            var data = await GetByIdAsync(updateModel.Id);
            if (data != null)
            {
                data.Name = updateModel.Name;
                data.SurName = updateModel.SurName;
                data.Biography = updateModel.Biography;
                data.DOB = updateModel.DOB;
                data.ImageFile = updateModel.ImageFile;
                //add for Movies
            }
        }
    }
}


