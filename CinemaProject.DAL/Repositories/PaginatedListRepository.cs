using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Repositories
{
    public class PaginatedListRepository<T> : List<T>
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => CurrentPage < TotalPages;
        public PaginatedListRepository(List<T> itemsList, int totalCount, int pageNumber, int pageSize)
        {
            TotalCount = totalCount;
            CurrentPage = pageNumber;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            AddRange(itemsList);
        }
        public static async Task<PaginatedListRepository<T>> ToPagedList(IQueryable<T> sourceList, int currentPage, int pageSize)
        {
            var count = await sourceList.CountAsync();
            var items = await sourceList.Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PaginatedListRepository<T>(items, count, currentPage, pageSize);
        }
    }
}