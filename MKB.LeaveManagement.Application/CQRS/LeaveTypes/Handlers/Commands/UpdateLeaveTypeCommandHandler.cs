using AutoMapper;
using FluentValidation;
using MediatR;
using MKB.LeaveManagement.Application.CQRS.LeaveTypes.Requests.Commands;
using MKB.LeaveManagement.Application.DTOs.LeaveType;
using MKB.LeaveManagement.Application.DTOs.LeaveType.Validators;
using MKB.LeaveManagement.Application.Exceptions;
using MKB.LeaveManagement.Application.Extensions;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using MKB.LeaveManagement.Application.Responses;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.CQRS.LeaveTypes.Handlers.Commands
{
    public class UpdateLeaveTypeCommandHandler : IRequestHandler<UpdateLeaveTypeCommand, BaseCommandResponse>
    {

        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;

        public UpdateLeaveTypeCommandHandler(ILeaveTypeRepository leaveTypeRepository, IMapper mapper)
        {
            _leaveTypeRepository = leaveTypeRepository;
            _mapper = mapper;
        }
        public async Task<BaseCommandResponse> Handle(UpdateLeaveTypeCommand command, CancellationToken cancellationToken)
        {
            var validator = new UpdateLeaveTypeDtoValidator();
            var validatorResult = await validator.ValidateAsync(command.LeaveTypeUpdateDto);
            if (validatorResult.IsValid == false)
                throw new ErrorValidationException(validatorResult);

            var response = new BaseCommandResponse();

            var leaveTypeExist = await _leaveTypeRepository.GetIdAsync(command.LeaveTypeUpdateDto.Id);

            if (leaveTypeExist == null)
            {
                response.Success = false;
                response.Message = "Modification a échoué !!!";
                response.Errors = validatorResult.Errors.Select(x => x.ErrorMessage).ToList();
            }
            else
            {
                leaveTypeExist = _mapper.Map(command.LeaveTypeUpdateDto, leaveTypeExist);

                //leaveTypeExist = command.LeaveTypeUpdateDto.UpdateLeaveTypeConversion();

                await _leaveTypeRepository.UpdateAsync(leaveTypeExist);
                response.Id = leaveTypeExist.Id;
                response.Success = true;
                response.Message = "Modification effectuée avec succès !!!";
            }

            return response;
        }
    }
}
