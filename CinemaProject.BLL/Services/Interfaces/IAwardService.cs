using CinemaProject.BLL.ViewModels.Award;
using CinemaProject.BLL.ViewModels.Country;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.Services.Interfaces
{
    public interface IAwardService
    {
        public Task CreateTypeAsync(AwardTypeVM createTypeModel);
        public Task<AwardTypeVM> GetTypeByIdAsync(int id);
        public Task<AwardTypeVM> UpdateTypeAsync(AwardTypeVM updateModel);
        public Task DeleteTypeAsync(int id);
        public Task<IEnumerable<AwardTypeVM>> GetAllTypeAsync();
    }
}

