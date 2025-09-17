using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.DTOs.LeaveType.Validators
{
    public class UpdateLeaveTypeDtoValidator : AbstractValidator<LeaveTypeUpdateDto>
    {
        public UpdateLeaveTypeDtoValidator() 
        {
            Include(new LeaveTypeUpdateDtoValidator());

            RuleFor(l => l.Id)
                .NotNull()
                .WithMessage("L'identifiant est obligatoire !!!");

            //RuleFor(l => l.Name)
            //    .NotEmpty()
            //    .NotNull()
            //    .MaximumLength(30);
                
        }
    }
}
