using MediatR;
using MKB.LeaveManagement.Application.DTOs.LeaveType;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.CQRS.LeaveTypes.Requests.Commands
{
    public class CreateLeaveTypeCommand : IRequest<string>
    {
        public CreateLeaveTypeDto CreateLeaveTypeDto { get; set; }

        //public CreateLeaveTypeCommand(CreateLeaveTypeDto createLeaveTypeDto)
        //{
        //    CreateLeaveTypeDto = createLeaveTypeDto;
        //}
    }
}
