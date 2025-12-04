using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.Award;
using CinemaProject.BLL.ViewModels.Country;
using CinemaProject.BLL.ViewModels.Genre;
using CinemaProject.BLL.ViewModels.Movie;
using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Entities.Filter;
using CinemaProject.DAL.Repositories;
using CinemaProject.DAL.Repositories.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace CinemaProject.BLL.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IAwardRepository _awardRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly IUnitOfWork _unitOfWork;
        public MovieService(IMovieRepository movieRepository, IAwardRepository awardRepository, IUnitOfWork unitOfWork, ICountryRepository countryRepository)
        {
            _movieRepository = movieRepository;
            _awardRepository = awardRepository;
            _unitOfWork = unitOfWork; 
            _countryRepository = countryRepository;
        }

        public async Task AddAward(int awardTypeId, int movieId, int year)//create ModelVM for arguments
        {
            var data = await _awardRepository.GetByIdAsync(awardTypeId);
            Award createModel = new Award()
            {
                MovieId = movieId,
                Year = year,
                AwardTypeId = awardTypeId,
            };
            await _awardRepository.CreateAsync(createModel);
            await _unitOfWork.Save();
        }

        public async Task AddPerson(MoviePersonVM model)
        {
            var data = await _movieRepository.GetByIdAsync(model.MovieId);
            data.MoviePeople ??= new List<MoviePerson>();
            bool exists = data.MoviePeople.Any(mp =>
           mp.PersonId == model.PersonId &&
           mp.MovieRole == model.MovieRole);

            if (!exists)
            {
                data.MoviePeople.Add(new MoviePerson
                {
                    MovieId = model.MovieId,
                    PersonId = model.PersonId,
                    MovieRole = model.MovieRole
                });
                await _unitOfWork.Save();
            }
        }

        public async Task CreateAsync(MovieVM model)//
        {

            Movie createModel = new Movie()
            {
                Name = model.Name,
                AgeRating = model.AgeRating,
                YearOfProduction = model.YearOfProduction,
                ImageFile = model.ImageFile,

            };

            await _movieRepository.CreateAsync(createModel);
            await _unitOfWork.Save();

            if (!model.CountryOfOriginIds.IsNullOrEmpty())
            {
                var Countries = (await _countryRepository.GetAllAsync()).Where(c => model.CountryOfOriginIds.Contains(c.Id)).ToList();
                createModel.CountriesOfOrigin = Countries.Select(c => new MovieCountry()
                {
                    MovieId = createModel.Id,
                    CountryId = c.Id
                }).ToList();
            }

            createModel.MovieGenres = model.GenreIds.Select(g => new MovieGenre()
            {
                GenreId = g,
                MovieId = createModel.Id
            }).ToList();


            await _unitOfWork.Save();
        }

        public async Task DeleteAsync(int id)
        {
            await _movieRepository.DeleteAsync(id);
            await _unitOfWork.Save();
        }

        public async Task<List<MovieInfoVM>> GetAllAsync(FilterMovie filterMovie, int currentPage, int pageSize)
        {
            var data = _movieRepository.GetAllAsync(filterMovie);
            var convertedData = data.Select(d => new MovieInfoVM
            {
                Id = d.Id,
                Name = d.Name,
                AgeRating = d.AgeRating,
                YearOfProduction = d.YearOfProduction,
                ImageFile = d.ImageFile,
                Genres = d.MovieGenres == null ? null
            : d.MovieGenres.Select(d => new GenreVM()
            {
                Id = d.Genre.Id,
                Name = d.Genre.Name,
            }).ToList()
            });

            return await PaginatedListRepository<MovieInfoVM>.ToPagedList(convertedData, currentPage, pageSize);
        }

        public async Task<List<MovieInfoVM>> GetAllAsync()//Change in GetAllAsync(Filter) sent  filter parameters with null.
        {
            var data = await _movieRepository.GetAllAsync();
            var convertedData = data.Select(d => new MovieInfoVM
            {
                Id = d.Id,
                Name = d.Name,
                AgeRating = d.AgeRating,
                YearOfProduction = d.YearOfProduction,
                ImageFile = d.ImageFile,
                Genres = d.MovieGenres == null ? null
            : d.MovieGenres.Select(d => new GenreVM()
            {
                Id = d.Genre.Id,
                Name = d.Genre.Name,
            }).ToList()
            }).ToList();

            return convertedData;
        }

        public async Task<MovieInfoVM> GetByIdAsync(int Id)
        {

            var data = await _movieRepository.GetByIdAsync(Id);
            if (data == null )
            {
                return null;
            }
            MovieInfoVM movieInfo = new MovieInfoVM
            {
                Id = data.Id,
                Name = data.Name,
                AgeRating = data.AgeRating,
                YearOfProduction = data.YearOfProduction,
                ImageFile = data.ImageFile,
            };
            var moviePerson = data.MoviePeople.Select(mp => new MoviePersonInfoVM()
            {
                MovieId = mp.MovieId,
                MovieRole = mp.MovieRole,
                PersonId = mp.PersonId,
                PersonName = mp.Person.Name,
                PersonSurName = mp.Person.SurName
            }).ToList();
            movieInfo.MoviePeople = moviePerson;
            var awards = data.Awards.Select(a => new AwardTypeVM()
            {
                Id = a.AwardType.Id,
                Description = a.AwardType.Description,
                ImageFile = a.AwardType.ImageFile,
                Year = a.Year,
                Name = a.AwardType.Name
            }).ToList();
            movieInfo.Awards = awards;

            var genres = data.MovieGenres.Select(g => new GenreVM()
            {
                Id = g.Genre.Id,
                Name = g.Genre.Name,
            }).ToList();
            movieInfo.Genres = genres;

            var genreIds = data.MovieGenres.Select(g => g.GenreId).ToList();
            movieInfo.GenreIds = genreIds;

            var countries = data.CountriesOfOrigin.Select(c => new CountryVM()
            {
                ImageFile = c.Country.ImageFile,
                Name = c.Country.Name
            }).ToList();
            movieInfo.CountryOfOrigin = countries;
            var countryIds = data.CountriesOfOrigin.Select(g => g.CountryId).ToList();
            movieInfo.GenreIds = genreIds;
            movieInfo.CountryOfOriginIds = countryIds;
            return movieInfo;


        }

        public async Task<MovieVM> UpdateAsync(MovieVM updateModel)
        {
            var data = await _movieRepository.GetByIdAsync(updateModel.Id);
            data.Name = updateModel.Name;
            data.AgeRating = updateModel.AgeRating;
            data.YearOfProduction = updateModel.YearOfProduction;
            data.MovieGenres = updateModel.GenreIds.Select(g => new MovieGenre
            {
                MovieId = updateModel.Id,
                GenreId = g
            }).ToList();
            data.ImageFile = updateModel.ImageFile == null ? data.ImageFile : updateModel.ImageFile;
            data.CountriesOfOrigin = updateModel.CountryOfOriginIds.Select(c => new MovieCountry
            {
                CountryId = c,
                MovieId = updateModel.Id
            }).ToList();

            await _movieRepository.UpdateAsync(data);
            await _unitOfWork.Save();
            return updateModel;
        }
    }
}
