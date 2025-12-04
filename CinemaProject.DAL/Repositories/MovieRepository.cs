using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Entities.Filter;
using CinemaProject.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CinemaProject.DAL.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly CinemaProjectDbContext _cinemaProjectDbContext;
        public MovieRepository(CinemaProjectDbContext cinemaProjectDbContext)
        {
            _cinemaProjectDbContext = cinemaProjectDbContext;
        }
        public async Task CreateAsync(Movie createModel)
        {
            await _cinemaProjectDbContext.Movies.AddAsync(createModel);
        }

        public async Task DeleteAsync(int id)
        {
           var data = await GetByIdAsync(id);
            _cinemaProjectDbContext.Remove(data);
        }

        public IQueryable<Movie> GetAllAsync(FilterMovie filterMovie)
        {
            IQueryable<Movie> data =
                _cinemaProjectDbContext.Movies
                //Where(m=>(filterMovie.MinYear<0|| m.YearOfProduction>=filterMovie.MinYear))
                
                .Include(co => co.CountriesOfOrigin).ThenInclude(c => c.Country).Include(mg => mg.MovieGenres).ThenInclude(g => g.Genre).Include(mp=> mp.MoviePeople)
                .AsNoTracking();
            
            
            //change to extension methods
            if (filterMovie.MinYear > 0)
            {
                data = data.Where(d => d.YearOfProduction >= filterMovie.MinYear);
            }
            if (filterMovie.MaxYear > 0)
            {
                data = data.Where(d => d.YearOfProduction <= filterMovie.MaxYear);
            }
            if (filterMovie.CountriesIds != null)
            {
                data = data.Where(d => d.CountriesOfOrigin.Any(c => filterMovie.CountriesIds.Contains(c.Country.Id)));
            }
            if (filterMovie.GenresIds != null)
            {
                data = data.Where(g => g.MovieGenres.Any(c => filterMovie.GenresIds.Contains(c.Genre.Id)));
            }
            if (!String.IsNullOrEmpty(filterMovie.Name))
            {  
            var splited = filterMovie.Name.Split("");
            data = data.Where(d => splited.Any(s => d.Name.Contains(s)));//filter
            }
           
          
            return data;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()//Change in GetAllAsync(Filter) sent  filter parameters with null.
        {
            IQueryable<Movie> data =  _cinemaProjectDbContext.Movies.Include(co => co.CountriesOfOrigin).ThenInclude(c => c.Country).
                                                                     Include(mg => mg.MovieGenres).ThenInclude(g => g.Genre).
                                                                     Include(mp => mp.MoviePeople).AsNoTracking();
            return data;
        }

        public async Task<Movie> GetByIdAsync(int id)//Sent AsNoTracking() as a parametr when in need
        {
          return await _cinemaProjectDbContext.Movies.Include(mp => mp.MoviePeople).ThenInclude(m => m.Person).
                                                      Include(a => a.Awards).ThenInclude(at => at.AwardType).
                                                      Include(mg => mg.MovieGenres).ThenInclude(g => g.Genre).
                                                      Include(co => co.CountriesOfOrigin).ThenInclude(c => c.Country).
                                                      FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task UpdateAsync(Movie updateModel)
        {
            var data = await GetByIdAsync(updateModel.Id);
            data.Name = updateModel.Name;
            data.Description = updateModel.Description;
            data.YearOfProduction = updateModel.YearOfProduction;
            data.ImageFile = updateModel.ImageFile;
            //Add for Comment,Actor
        }
    }
}
