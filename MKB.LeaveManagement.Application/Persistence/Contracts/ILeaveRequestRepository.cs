using MKB.LeaveManagement.Application.DTOs.LeaveRequest;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.Persistence.Contracts
{
    public interface ILeaveRequestRepository : IGenericRepository<LeaveRequest>
    {
        Task<LeaveRequest> GetLeaveRequestById(int id);
        Task<List<LeaveRequest>> GetAllLeaveRequest();
        Task ChangeApprovedMethod(LeaveRequest leaveRequest, bool? changeApproved);
    }
}
