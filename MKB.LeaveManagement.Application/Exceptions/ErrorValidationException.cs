using FluentValidation.Results;
using MKB.LeaveManagement.Application.DTOs.LeaveType;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.Exceptions
{
    public class ErrorValidationException : ApplicationException
    {
        public List<string> Errors { get; set; } = new List<string>();

        public ErrorValidationException(ValidationResult validations) 
        { 
            foreach (var error in validations.Errors) 
            {  
                Errors.Add(error.ErrorMessage); 
            }
        }
    }
}
