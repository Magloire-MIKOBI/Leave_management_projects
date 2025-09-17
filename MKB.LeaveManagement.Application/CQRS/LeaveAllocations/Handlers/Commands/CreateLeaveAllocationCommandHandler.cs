using AutoMapper;
using FluentValidation;
using MediatR;
using MKB.LeaveManagement.Application.CQRS.LeaveAllocations.Requests.Commands;
using MKB.LeaveManagement.Application.CQRS.LeaveRequests.Requests.Commands;
using MKB.LeaveManagement.Application.DTOs.LeaveAllocation.Validators;
using MKB.LeaveManagement.Application.Exceptions;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.CQRS.LeaveAllocations.Handlers.Commands
{
    public class CreateLeaveAllocationCommandHandler : IRequestHandler<CreateLeaveAllocationCommand, int>
    {
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;

        public CreateLeaveAllocationCommandHandler(
            ILeaveAllocationRepository leaveAllocationRepository, 
            ILeaveTypeRepository leaveTypeRepository, 
            IMapper mapper)
        {
            _leaveAllocationRepository = leaveAllocationRepository;
            _leaveTypeRepository = leaveTypeRepository;
            _mapper = mapper;
        }
        public async Task<int> Handle(CreateLeaveAllocationCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateLeaveAllocationDtoValidator(_leaveTypeRepository);
            var validatorResult = await validator.ValidateAsync(request.CreateLeaveAllocationDto);
            if (validatorResult.IsValid == false)
                throw new ErrorValidationException(validatorResult);

            var leaveAllocation = _mapper.Map<LeaveAllocation>(request.CreateLeaveAllocationDto);

            leaveAllocation = await _leaveAllocationRepository.AddAsync(leaveAllocation);

            return leaveAllocation.Period;
        }
    }
}
