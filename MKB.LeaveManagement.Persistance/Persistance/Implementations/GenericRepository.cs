using Microsoft.EntityFrameworkCore;
using MKB.LeaveManagement.Application.Exceptions;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using MKB.LeaveManagement.Persistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Persistance.Persistance.Implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        public LeaveManagementDbContext _dbContext { get; set; }
        public GenericRepository(LeaveManagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<T> AddAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return entity;
        }

        public async Task DeleteAsync(T entity)
        {
            //_dbContext.Set<T>().Remove(entity);
            _dbContext.Entry(entity).State = EntityState.Deleted;
            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> Exists(int id)
        {
            var obj = await GetIdAsync(id);
            if (obj != null)
                return true;

            return false;
        }

        public async Task<IReadOnlyList<T>> GetAllAsync() => await _dbContext.Set<T>().ToListAsync();

        public async Task<T> GetIdAsync(int id) => await _dbContext.Set<T>().FindAsync(id);

        public async Task UpdateAsync(T entity)
        {
            //_dbContext.Update(entity);
            _dbContext.Entry(entity).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
        }
    }
}
