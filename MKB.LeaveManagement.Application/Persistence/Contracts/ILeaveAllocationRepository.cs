using MKB.LeaveManagement.Application.DTOs;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.Persistence.Contracts
{
    public interface ILeaveAllocationRepository : IGenericRepository<LeaveAllocation>
    {
        Task<LeaveAllocation> GetLeaveAllocationById(int id);
        Task<List<LeaveAllocation>> GetAllLeaveAllocation();
    }
}
