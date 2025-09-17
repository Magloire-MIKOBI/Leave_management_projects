using MKB.LeaveManagement.Application.DTOs.LeaveType;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MKB.LeaveManagement.Application.Extensions
{
    internal static class UpdateLeaveTypeExtension
    {
        public static LeaveType UpdateLeaveTypeConversion(this LeaveTypeUpdateDto value)
        {
            return new LeaveType
            {
                Name = value.Name,
                DefaultDays = value.DefaultDays,
                LastModifiedDate = value.LastModdifiedDate,
                LastModifiedBy = value.LastModdifiedBy
            };
        }
    }
}
