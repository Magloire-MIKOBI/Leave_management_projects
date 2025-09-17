using AutoMapper;
using MediatR;
using MKB.LeaveManagement.Application.CQRS.LeaveAllocations.Requests.Queries;
using MKB.LeaveManagement.Application.DTOs.LeaveAllocation;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.CQRS.LeaveAllocations.Handlers.Queries
{
    public class GetLeaveAllocationListRequestHandler : IRequestHandler<GetLeaveAllocationListRequest, List<LeaveAllocationDto>>
    {
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;
        private readonly IMapper _mapper;

        public GetLeaveAllocationListRequestHandler(ILeaveAllocationRepository leaveAllocationRepository, IMapper mapper)
        {
            _leaveAllocationRepository = leaveAllocationRepository;
            _mapper = mapper;
        }
        public async Task<List<LeaveAllocationDto>> Handle(GetLeaveAllocationListRequest request, CancellationToken cancellationToken)
        {
            var LeaveAllocations = await _leaveAllocationRepository.GetAllLeaveAllocation();

            return _mapper.Map<List<LeaveAllocationDto>>(LeaveAllocations);
        }
    }
}
