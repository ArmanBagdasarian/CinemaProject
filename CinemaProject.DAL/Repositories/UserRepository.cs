using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Runtime.CompilerServices;

namespace CinemaProject.DAL.Repositories
{

    public class UserRepository : IUserRepository
    {
        private readonly CinemaProjectDbContext _cinemaProjectDbContext;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        public UserRepository(CinemaProjectDbContext cinemaProjectDbContext, UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _cinemaProjectDbContext = cinemaProjectDbContext;
            _userManager = userManager;
            _signInManager = signInManager;
        }
      
        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<User>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<User> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(User updateModel)
        {
            throw new NotImplementedException();
        }
    }
}
