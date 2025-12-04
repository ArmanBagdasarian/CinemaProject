using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.Award;
using CinemaProject.BLL.ViewModels.Country;
using CinemaProject.BLL.ViewModels.Movie;
using CinemaProject.BLL.ViewModels.Person;
using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories.Interfaces;

namespace CinemaProject.BLL.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _personRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly IAwardRepository _awardRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PersonService(IPersonRepository personRepository, ICountryRepository countryRepository, IAwardRepository awardRepository, IUnitOfWork unitOfWork)
        {
            _personRepository = personRepository;
            _unitOfWork = unitOfWork;
            _countryRepository = countryRepository;
            _awardRepository = awardRepository;
        }
        public async Task AddAward(int awardId, int personId, int year)//create ModelVM for arguments
        {
            var data = await _awardRepository.GetByIdAsync(awardId);
            if (data != null)
            {
                Award createModel = new Award()
                {
                    PersonId = personId,
                    Year = year,
                    AwardTypeId = awardId,
                };
                await _awardRepository.CreateAsync(createModel);
                await _unitOfWork.Save();

            }
        }

        public async Task AddMovie(MoviePersonVM model)
        {
            var data = await _personRepository.GetByIdAsync(model.PersonId);
            if (data != null)
            {
                data.MoviePeople ??= new List<MoviePerson>();
                bool exists = data.MoviePeople.Any(mp =>
               mp.MovieId == model.MovieId &&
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
        }
        public async Task CreateAsync(PersonVM model)
        {
            Person createModel = new Person()
            {
                Name = model.Name,
                SurName = model.SurName,
                Height = model.Height,
                Biography = model.Biography,
                DOB = model.DOB,
                ImageFile = model.ImageFile
            };
            if (model.CountryOfBirthId.HasValue)
            {
                var Country = await _countryRepository.GetByIdAsync(model.CountryOfBirthId.Value);
                createModel.CountryOfBirth = Country;
            }
            if (model.AwardsId != null && model.AwardsId.Any())
            {
                var data = await _awardRepository.GetAllAsync();
                var awards = data.Where(a => model.AwardsId.Contains(a.Id)).ToList();
            }
            await _personRepository.CreateAsync(createModel);
            await _unitOfWork.Save();
        }

        public async Task DeleteAsync(int id)
        {
            await _personRepository.DeleteAsync(id);
            await _unitOfWork.Save();
        }

        public async Task<List<PersonInfoVM>> GetAllAsync()
        {
            var data = await _personRepository.GetAllAsync();
  
            return data.Select(d => new PersonInfoVM()
            {
                Id = d.Id,
                Name = d.Name,
                SurName = d.SurName,
                DOB = d.DOB,
                ImageFile = d.ImageFile,
                Height = d.Height,
                CountryOfBirth = d.CountryOfBirth == null ? null
            : new CountryVM
            {
                Id = d.CountryOfBirth.Id,
                Name = d.CountryOfBirth.Name,
                ImageFile = d.CountryOfBirth.ImageFile
            }
            }).ToList();
        }

        public async Task<PersonInfoVM> GetByIdAsync(int Id)
        {
            var data = await _personRepository.GetByIdAsync(Id);
            if (data == null)
            {
                return null;
            }
            PersonInfoVM personInfo = new PersonInfoVM()
            {
                Id = data.Id,
                Name = data.Name,
                SurName = data.SurName,
                Biography = data.Biography,
                DOB = data.DOB,
                Height = data.Height,
                ImageFile = data.ImageFile,
            };

            CountryVM country = new CountryVM()
            {
                Id = data.CountryOfBirth.Id,
                Name = data.CountryOfBirth.Name,
            };
            personInfo.CountryOfBirth = country;

            var awards = data.Awards.Select(a => new AwardTypeVM()
            {
                Id = a.AwardType.Id,
                Name = a.AwardType.Name,
                Year = a.Year,
                Description = a.AwardType.Description,
                ImageFile = a.AwardType.ImageFile
            }).ToList();
            personInfo.Awards = awards;

            var moviePerson = data.MoviePeople.Select(mp => new PersonMovieInfoVM()
            {
                MovieId = mp.MovieId,
                MovieRole = mp.MovieRole,
                PersonId = mp.PersonId,
                MovieName = mp.Movie.Name
            }).ToList();
            personInfo.MoviePeople = moviePerson;

            return personInfo;
        }

        public async Task<PersonVM> UpdateAsync(PersonVM updateModel)
        {
            var data = await _personRepository.GetByIdAsync(updateModel.Id);
            if (data == null)
            {
                return null;
            }
            data.Name = updateModel.Name;
            data.SurName = updateModel.SurName;
            data.ImageFile = updateModel.ImageFile == null ? data.ImageFile : updateModel.ImageFile;
            data.Biography = updateModel.Biography;
            data.DOB = updateModel.DOB;

            await _personRepository.UpdateAsync(data);
            await _unitOfWork.Save();

            return updateModel;
        }
    }
}
