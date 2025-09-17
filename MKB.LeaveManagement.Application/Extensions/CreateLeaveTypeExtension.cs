using MKB.LeaveManagement.Application.DTOs.LeaveType;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.Extensions
{
    public static class CreateLeaveTypeExtension
    {
        public static LeaveType CreateLeaveTypeConversion(this CreateLeaveTypeDto value)
        {
            return new LeaveType
            {
                Name = value.Name,
                DefaultDays = value.DefaultDays,
                DateCreated = value.DateCreated,
                CreatedBy = value.CreatedBy
            };
        }
    }
}
