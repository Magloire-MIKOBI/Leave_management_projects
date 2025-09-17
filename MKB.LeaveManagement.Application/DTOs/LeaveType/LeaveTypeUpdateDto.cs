using MKB.LeaveManagement.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.DTOs.LeaveType
{
    public class LeaveTypeUpdateDto : BaseDto, ILeaveTypeUpdateDto
    {
        public string Name { get; set; }
        public int DefaultDays { get; set; }
        public DateTime LastModdifiedDate { get; set; }
        public string LastModdifiedBy { get; set; }
    }
}
