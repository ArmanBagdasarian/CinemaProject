using CinemaProject.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CinemaProjectDbContext _cinemaProjectDbContext;   
        public UnitOfWork(CinemaProjectDbContext cinemaProjectDbContext)
        {
            _cinemaProjectDbContext = cinemaProjectDbContext;
        }
        public async Task Save()
        {
           _cinemaProjectDbContext.SaveChanges();
        }
    }
}
