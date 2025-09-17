using MediatR;
using MKB.LeaveManagement.Application.DTOs.LeaveType;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.CQRS.LeaveTypes.Requests.Queries
{
    public class GetLeaveTypeByIdRequest : IRequest<LeaveTypeDto>
    {
        public int Id { get; set; }

        public GetLeaveTypeByIdRequest(int nouvelId)
        {
            Id = nouvelId;
        }
    }
}
