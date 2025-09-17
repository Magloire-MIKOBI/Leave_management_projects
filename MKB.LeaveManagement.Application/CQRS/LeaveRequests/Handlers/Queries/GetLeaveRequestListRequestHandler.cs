using AutoMapper;
using MediatR;
using MKB.LeaveManagement.Application.CQRS.LeaveRequests.Requests.Queries;
using MKB.LeaveManagement.Application.DTOs;
using MKB.LeaveManagement.Application.DTOs.LeaveRequest;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.CQRS.LeaveRequests.Handlers.Queries
{
    public class GetLeaveRequestListRequestHandler : IRequestHandler<GetLeaveRequestListRequest, List<LeaveRequestListDto>>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IMapper _mapper;

        public GetLeaveRequestListRequestHandler(ILeaveRequestRepository leaveRequestRepository, IMapper mapper)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _mapper = mapper;
        }
        public async Task<List<LeaveRequestListDto>> Handle(GetLeaveRequestListRequest request, CancellationToken cancellationToken)
        {
            var LeaveRequests = await _leaveRequestRepository.GetAllLeaveRequest();

            return _mapper.Map<List<LeaveRequestListDto>>(LeaveRequests);
        }
    }
}
