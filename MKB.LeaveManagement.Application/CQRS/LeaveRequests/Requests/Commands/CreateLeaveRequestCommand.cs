using MediatR;
using MKB.LeaveManagement.Application.DTOs.LeaveRequest;
using MKB.LeaveManagement.Application.DTOs.LeaveType;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.CQRS.LeaveRequests.Requests.Commands
{
    public class CreateLeaveRequestCommand : IRequest<int>
    {
        public CreateLeaveRequestDto CreateLeaveRequestDto { get; set; }
    }
}
