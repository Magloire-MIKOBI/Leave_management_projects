using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using MKB.LeaveManagement.Application.CQRS.LeaveRequests.Requests.Commands;
using MKB.LeaveManagement.Application.DTOs.LeaveRequest;
using MKB.LeaveManagement.Application.DTOs.LeaveRequest.Validators;
using MKB.LeaveManagement.Application.Exceptions;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.CQRS.LeaveRequests.Handlers.Commands
{
    public class CreateLeaveRequestCommandHandler : IRequestHandler<CreateLeaveRequestCommand, int>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;

        public CreateLeaveRequestCommandHandler(
            ILeaveRequestRepository leaveRequestRepository,
            ILeaveTypeRepository leaveTypeRepository,
        IMapper mapper)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _leaveTypeRepository = leaveTypeRepository;
            _mapper = mapper;
        }
        public async Task<int> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateLeaveRequestDtoValidator(_leaveTypeRepository);
            var validatorResult = await validator.ValidateAsync(request.CreateLeaveRequestDto);
            if (validatorResult.IsValid == false)
                throw new ErrorValidationException(validatorResult);


            var leaveRequest = _mapper.Map<LeaveRequest>(request.CreateLeaveRequestDto);

            leaveRequest = await _leaveRequestRepository.AddAsync(leaveRequest);

            return leaveRequest.LeaveTypeId;
        }
    }
}
