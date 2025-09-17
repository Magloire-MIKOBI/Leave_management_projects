using FluentValidation;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.DTOs.LeaveAllocation.Validators
{
    public class UpdateLeaveAllocationDtoValidator : AbstractValidator<UpdateLeaveAllocationDto>
    {
        private ILeaveTypeRepository _leaveTypeRepository { get; set; }
        public UpdateLeaveAllocationDtoValidator(ILeaveTypeRepository leaveTypeRepository) 
        {
            _leaveTypeRepository = leaveTypeRepository;
            Include(new LeaveAllocationDtoValidator(_leaveTypeRepository));

            RuleFor(l => l.Id)
                .NotNull()
                .WithMessage("L'identifiant ne doit pas être nul, veillez preciser une valeur correcte.");
        }
    }
}
