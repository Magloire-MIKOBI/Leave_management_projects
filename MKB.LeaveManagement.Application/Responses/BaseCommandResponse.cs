using MKB.LeaveManagement.Application.DTOs.LeaveType;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.Responses
{
    public class BaseCommandResponse
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
        public List<string> Errors { get; set; }
    }
}
