using Microsoft.EntityFrameworkCore;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using MKB.LeaveManagement.Domain;
using MKB.LeaveManagement.Persistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Persistance.Persistance.Implementations
{
    public class LeaveAllocationRepository : GenericRepository<LeaveAllocation>, ILeaveAllocationRepository
    {
        public LeaveManagementDbContext _dbContext { get; set; }
        public LeaveAllocationRepository(LeaveManagementDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<LeaveAllocation>> GetAllLeaveAllocation() => 
            await _dbContext.LeaveAllocations.Include(l => l.LeaveType)
                                             .ToListAsync();

        public async Task<LeaveAllocation?> GetLeaveAllocationById(int id) =>
            await _dbContext.LeaveAllocations.Include(l => l.LeaveType)
                                             .Where(l => l.LeaveTypeId == id)
                                             .FirstOrDefaultAsync();
        
    }
}
