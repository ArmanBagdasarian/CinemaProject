using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.User;
using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CinemaProject.BLL.Services
{
    public class UserService : IUserService

    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task DeleteAsync(int id)
        {
            await _userRepository.DeleteAsync(id);
            await _unitOfWork.Save();
        }

        public async Task<IEnumerable<UsersInfoVM>> GetAllAsync()
        {
            var data = await _userRepository.GetAllAsync();
            return data.Select(d => new UsersInfoVM()
            {
                NickName = d.Nickname,
                DOB = d.DOB,
                Avatar = d.Avatar,
            }).ToList();
        }

        public async Task<UserInfoVM> GetByIdAsync(int id)
        {
            var data = await _userRepository.GetByIdAsync(id);
            UserInfoVM userInfoVM = new UserInfoVM()
            {
                Avatar = data.Avatar,
                NickName = data.Nickname,
                DOB = data.DOB
            };
            return userInfoVM;
        }



        public Task UpdateAsync(User updateModel)
        {
            throw new NotImplementedException();
        }
    }
}
