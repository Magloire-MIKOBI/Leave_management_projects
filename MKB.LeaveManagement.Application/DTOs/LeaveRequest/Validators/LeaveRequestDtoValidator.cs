using FluentValidation;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.DTOs.LeaveRequest.Validators
{
    public class LeaveRequestDtoValidator : AbstractValidator<ILeaveRequestDto>
    {
        private ILeaveTypeRepository _leaveTypeRepository;
        public LeaveRequestDtoValidator(ILeaveTypeRepository leaveTypeRepository) 
        {
            _leaveTypeRepository = leaveTypeRepository;

            RuleFor(l => l.StartDate)
                .LessThan(l => l.EndDate)
                .WithMessage("La date de début doit-être inférieure à la date de fin.");

            RuleFor(l => l.EndDate)
                .GreaterThan(l => l.StartDate)
                .WithMessage("La date de fin doit-être supérieure à la date de début.");

            RuleFor(l => l.LeaveTypeId)
                .GreaterThan(0)
                .MustAsync(async (id, token) =>
                {
                    var leaveType = await _leaveTypeRepository.Exists(id);
                    return ! leaveType;
                });
        }
    }
}
