using FluentValidation;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.DTOs.LeaveAllocation.Validators
{
    public class LeaveAllocationDtoValidator : AbstractValidator<ILeaveAllocationDto>
    {
        private ILeaveTypeRepository _leaveTypeRepository { get; set; }
        public LeaveAllocationDtoValidator(ILeaveTypeRepository leaveTypeRepository)
        {
            _leaveTypeRepository = leaveTypeRepository;

            RuleFor(l => l.NumberOfDays)
                .GreaterThan(0)
                .WithMessage("Le nombre de jours doit-être strictement supérieur à 0");

            RuleFor(l => l.Period)
                .GreaterThanOrEqualTo(DateTime.Now.Day)
                .WithMessage("La période doit-être supérieur ou égale à aujourd'hui");

            RuleFor(l => l.LeaveTypeId)
                .GreaterThan(0)
                .MustAsync(async (id, token) =>
                {
                    var leaveType = await _leaveTypeRepository.Exists(id);
                    return !leaveType;
                });
        }
    }
}
