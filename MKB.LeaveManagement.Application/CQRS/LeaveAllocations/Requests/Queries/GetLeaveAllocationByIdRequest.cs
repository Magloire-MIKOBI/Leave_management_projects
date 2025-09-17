using MediatR;
using MKB.LeaveManagement.Application.DTOs.LeaveAllocation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.CQRS.LeaveAllocations.Requests.Queries
{
    public class GetLeaveAllocationByIdRequest : IRequest<LeaveAllocationDto>
    {
        public int Id { get; set; }
    }
}
