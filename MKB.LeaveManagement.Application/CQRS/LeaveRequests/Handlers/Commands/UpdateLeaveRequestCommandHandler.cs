using AutoMapper;
using FluentValidation;
using MediatR;
using MKB.LeaveManagement.Application.CQRS.LeaveAllocations.Requests.Commands;
using MKB.LeaveManagement.Application.CQRS.LeaveRequests.Requests.Commands;
using MKB.LeaveManagement.Application.DTOs.LeaveAllocation.Validators;
using MKB.LeaveManagement.Application.DTOs.LeaveRequest.Validators;
using MKB.LeaveManagement.Application.Exceptions;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.CQRS.LeaveRequests.Handlers.Commands
{
    public class UpdateLeaveRequestCommandHandler : IRequestHandler<UpdateLeaveRequestCommand, Unit>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;

        public UpdateLeaveRequestCommandHandler(ILeaveRequestRepository leaveRequestRepository, ILeaveTypeRepository leaveTypeRepository, IMapper mapper)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _leaveTypeRepository = leaveTypeRepository;
            _mapper = mapper;
        }
        public async Task<Unit> Handle(UpdateLeaveRequestCommand request, CancellationToken cancellationToken)
        {

            var validator = new UpdateLeaveRequestDtoValidator(_leaveTypeRepository);
            var validatorResult = await validator.ValidateAsync(request.UpdateLeaveRequestDto);
            if (validatorResult.IsValid == false)
                throw new ErrorValidationException(validatorResult);


            var leaveRequest = await _leaveRequestRepository.GetIdAsync(request.Id);

            if (request.UpdateLeaveRequestDto != null) 
            {
                _mapper.Map(request.UpdateLeaveRequestDto, leaveRequest);

                await _leaveRequestRepository.UpdateAsync(leaveRequest);
            }
            else if (request.ChangeApproved != null) 
            {
                await _leaveRequestRepository.ChangeApprovedMethod(leaveRequest, request.ChangeApproved.Approved);
            }

            return Unit.Value;
        }
    }
}
