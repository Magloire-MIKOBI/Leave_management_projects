using MediatR;
using MKB.LeaveManagement.Application.DTOs.LeaveRequest;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.CQRS.LeaveRequests.Requests.Queries
{
    public class GetLeaveRequestByIdRequest : IRequest<LeaveRequestDto>
    {
        public int Id { get; set; }
    }
}
