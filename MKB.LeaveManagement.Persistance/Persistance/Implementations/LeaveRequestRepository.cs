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
    public class LeaveRequestRepository : GenericRepository<LeaveRequest>, ILeaveRequestRepository
    {
        public LeaveManagementDbContext _dbContext { get; set; }

        public LeaveRequestRepository(LeaveManagementDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<LeaveRequest> GetLeaveRequestById(int id) => 
            await _dbContext.LeaveRequests.Include(l => l.LeaveType)
                            .FirstOrDefaultAsync(l => l.LeaveTypeId == id);

        public async Task<List<LeaveRequest>> GetAllLeaveRequest() => 
            await _dbContext.LeaveRequests.Include(l => l.LeaveType).ToListAsync();

        public Task ChangeApprovedMethod(LeaveRequest leaveRequest, bool? changeApproved)
        {
            throw new NotImplementedException();
        }

        
    }
}
