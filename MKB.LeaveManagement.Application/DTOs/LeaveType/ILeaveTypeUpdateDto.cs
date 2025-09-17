using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.DTOs.LeaveType
{
    public interface ILeaveTypeUpdateDto
    {
        public string Name { get; set; }
        public int DefaultDays { get; set; }
        public DateTime LastModdifiedDate { get; set; }
        public string LastModdifiedBy { get; set; }
    }
}
