using FluentValidation;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.DTOs.LeaveType.Validators
{
    public class LeaveTypeUpdateDtoValidator : AbstractValidator<ILeaveTypeUpdateDto>
    {
        public LeaveTypeUpdateDtoValidator() 
        {

            RuleFor(l => l.Name)
                .NotNull()
                .WithMessage("Le type de congès est obligatoire !!!")
                .MaximumLength(100)
                .WithMessage("Le nombre de caractère ne doit pas dépasser 100");

            RuleFor(l => l.DefaultDays)
                .NotNull()
                .WithMessage("Le type de congès est obligatoire !!!");
        }
    }
}
