using MediatR;
using MKB.LeaveManagement.Application.DTOs.LeaveType;
using MKB.LeaveManagement.Application.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.CQRS.LeaveTypes.Requests.Commands
{
    public class UpdateLeaveTypeCommand : IRequest<BaseCommandResponse>
    {
        public LeaveTypeUpdateDto LeaveTypeUpdateDto { get; set; }

        public UpdateLeaveTypeCommand(LeaveTypeUpdateDto leaveTypeUpdateDto)
        {
            LeaveTypeUpdateDto = leaveTypeUpdateDto;

        }
    }
}
