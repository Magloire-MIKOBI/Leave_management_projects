using AutoMapper;
using MediatR;
using MKB.LeaveManagement.Application.CQRS.LeaveTypes.Requests.Queries;
using MKB.LeaveManagement.Application.DTOs.LeaveType;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Application.CQRS.LeaveTypes.Handlers.Queries
{
    public class GetLeaveTypeByIdRequestHandler : IRequestHandler<GetLeaveTypeByIdRequest, LeaveTypeDto>
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;

        public GetLeaveTypeByIdRequestHandler(ILeaveTypeRepository leaveTypeRepository, IMapper mapper)
        {
            _leaveTypeRepository = leaveTypeRepository;
            _mapper = mapper;
        }
        public async Task<LeaveTypeDto> Handle(GetLeaveTypeByIdRequest request, CancellationToken cancellationToken)
        {
            var value = await _leaveTypeRepository.Exists(request.Id);

            if (value)
            {
                var leaveType = await _leaveTypeRepository.GetIdAsync(request.Id);
                return _mapper.Map<LeaveTypeDto>(leaveType);
            }  
            else
                return null;

            
        }
    }
}
