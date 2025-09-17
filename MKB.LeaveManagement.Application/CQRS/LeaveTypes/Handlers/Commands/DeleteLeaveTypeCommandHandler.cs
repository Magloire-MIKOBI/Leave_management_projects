using AutoMapper;
using MediatR;
using MKB.LeaveManagement.Application.CQRS.LeaveRequests.Requests.Commands;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using MKB.LeaveManagement.Application.CQRS.LeaveTypes.Requests.Commands;
using FluentValidation.Results;
using MKB.LeaveManagement.Application.Exceptions;

namespace MKB.LeaveManagement.Application.CQRS.LeaveTypes.Handlers.Commands
{
    public class DeleteLeaveTypeCommandHandler : IRequestHandler<DeleteLeaveTypeCommand>
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;

        public DeleteLeaveTypeCommandHandler(ILeaveTypeRepository leaveTypeRepository, IMapper mapper)
        {
            _leaveTypeRepository = leaveTypeRepository;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(DeleteLeaveTypeCommand command, CancellationToken cancellationToken)
        {
            var leaveType = await _leaveTypeRepository.GetIdAsync(command.Id);

            if (leaveType == null)
                throw new NotFoundException(nameof(leaveType), command.Id);

            await _leaveTypeRepository.DeleteAsync(leaveType);

            return Unit.Value;
        }
    }
}
