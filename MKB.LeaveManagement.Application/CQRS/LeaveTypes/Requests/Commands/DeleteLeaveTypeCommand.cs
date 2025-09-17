using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.CQRS.LeaveTypes.Requests.Commands
{
    public class DeleteLeaveTypeCommand : IRequest
    {
        public int Id { get; set; }

        public DeleteLeaveTypeCommand(int identifiant)
        {
            Id = identifiant;
        }
    }
}
