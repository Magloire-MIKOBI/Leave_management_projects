using AutoMapper;
using MediatR;
using MKB.LeaveManagement.Application.CQRS.LeaveRequests.Requests.Queries;
using MKB.LeaveManagement.Application.DTOs.LeaveRequest;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.CQRS.LeaveRequests.Handlers.Queries
{
    public class GetLeaveRequestByIdRequestHandler : IRequestHandler<GetLeaveRequestByIdRequest, LeaveRequestDto>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IMapper _mapper;

        public GetLeaveRequestByIdRequestHandler(ILeaveRequestRepository leaveRequestRepository, IMapper mapper)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _mapper = mapper;
        }
        public async Task<LeaveRequestDto> Handle(GetLeaveRequestByIdRequest request, CancellationToken cancellationToken)
        {
            var leaveRequest = await _leaveRequestRepository.GetLeaveRequestById(request.Id);

            return _mapper.Map<LeaveRequestDto>(leaveRequest);
        }
    }
}
