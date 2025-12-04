using CinemaProject.BLL.ViewModels.User;
using CinemaProject.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.Services.Interfaces
{
    public interface IUserService
    {
        public Task<UserInfoVM> GetByIdAsync(int id);
        public Task UpdateAsync(User updateModel);
        public Task DeleteAsync(int id);
        public Task<IEnumerable<UsersInfoVM>> GetAllAsync();
    }
}
