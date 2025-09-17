using AutoMapper;
using FluentValidation;
using MediatR;
using MKB.LeaveManagement.Application.CQRS.LeaveTypes.Requests.Commands;
using MKB.LeaveManagement.Application.DTOs.LeaveType;
using MKB.LeaveManagement.Application.DTOs.LeaveType.Validators;
using MKB.LeaveManagement.Application.Exceptions;
using MKB.LeaveManagement.Application.Extensions;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.CQRS.LeaveTypes.Handlers.Commands
{
    public class CreateLeaveTypeCommandHandler : IRequestHandler<CreateLeaveTypeCommand, string>
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;

        public CreateLeaveTypeCommandHandler(ILeaveTypeRepository leaveTypeRepository, IMapper mapper) 
        {
            _leaveTypeRepository = leaveTypeRepository;
            _mapper = mapper;
        }
        public async Task<string> Handle(CreateLeaveTypeCommand command, CancellationToken cancellationToken)
        {
            var validator = new CreateLeaveTypeDtoValidator();
            var validatorResult = await validator.ValidateAsync(command.CreateLeaveTypeDto);
            
            if (validatorResult.IsValid == false)
                throw new ErrorValidationException(validatorResult);


            var leaveType = command.CreateLeaveTypeDto.CreateLeaveTypeConversion();

            //var leaveType = new LeaveType();

            //leaveType = _mapper.Map(command.CreateLeaveTypeDto, leaveType);

            await _leaveTypeRepository.AddAsync(leaveType);

            return $"Le type de congé portant l'identifiant {leaveType.Id} est crée avec succès.";
        }
    }
}
