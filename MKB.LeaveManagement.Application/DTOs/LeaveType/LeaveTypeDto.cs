using MKB.LeaveManagement.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.DTOs.LeaveType
{
    public class LeaveTypeDto : BaseDto,  ILeaveTypeDto
    {
        public string Name { get; set; }
        public int DefaultDays { get; set; }
        public DateTime DateCreated { get; set; }
        public string CreatedBy { get; set; }
        public DateTime LastModdifiedDate { get; set; }
        public string LastModdifiedBy { get; set; }
    }
}
