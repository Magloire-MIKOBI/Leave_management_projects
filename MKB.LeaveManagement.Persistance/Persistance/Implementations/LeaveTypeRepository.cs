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
    public class LeaveTypeRepository : GenericRepository<LeaveType>, ILeaveTypeRepository
    {
        public LeaveManagementDbContext _dbContext { get; set; }
        public LeaveTypeRepository(LeaveManagementDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
