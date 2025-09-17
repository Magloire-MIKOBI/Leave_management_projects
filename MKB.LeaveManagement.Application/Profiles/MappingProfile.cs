using AutoMapper;
using MKB.LeaveManagement.Application.DTOs.LeaveAllocation;
using MKB.LeaveManagement.Application.DTOs.LeaveRequest;
using MKB.LeaveManagement.Application.DTOs.LeaveType;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        { 
            CreateMap<LeaveType, LeaveTypeDto>().ReverseMap();

            CreateMap<LeaveAllocation, LeaveAllocationDto>().ReverseMap();

            CreateMap<LeaveRequest, LeaveRequestDto>().ReverseMap();

            CreateMap<LeaveRequest, LeaveRequestListDto>().ReverseMap();
        }
    }
}
