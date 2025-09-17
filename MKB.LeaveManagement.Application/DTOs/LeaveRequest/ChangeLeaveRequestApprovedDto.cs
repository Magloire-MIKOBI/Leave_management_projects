using MKB.LeaveManagement.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.DTOs.LeaveRequest
{
    public class ChangeLeaveRequestApprovedDto : BaseDto
    {
        public bool? Approved { get; set; }
    }
}
