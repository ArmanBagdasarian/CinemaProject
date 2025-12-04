using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
         Task Save();
    }
}
