using MediatR;
using Microsoft.AspNetCore.Mvc;
using MKB.LeaveManagement.Application.CQRS.LeaveTypes.Requests.Commands;
using MKB.LeaveManagement.Application.CQRS.LeaveTypes.Requests.Queries;
using MKB.LeaveManagement.Application.DTOs.LeaveType;
using MKB.LeaveManagement.Application.Responses;
using System.Collections.Generic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MKB.LeaveManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveTypeController : ControllerBase
    {
        public readonly IMediator _mediator;

        public LeaveTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }
        // GET: api/<LeaveTypeController>


        [HttpGet]
        /// <summary>
        ///     Cette methode renvoie la totalité des données dans la table LeaveType
        /// </summary>
        /// <returns>LeaveType</returns>
        public async Task<ActionResult<List<LeaveTypeDto>>> GetAll()
        {
            var LeaveTypes = await _mediator.Send(new GetLeaveTypeListRequest());

            return Ok(LeaveTypes);
        }
            

        // GET api/<LeaveTypeController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveTypeDto>> GetById(int id)
        {
            var leaveType = await _mediator.Send(new GetLeaveTypeByIdRequest(id));

            return Ok(leaveType);
        }

        // POST api/<LeaveTypeController>
        [HttpPost]
        public async Task<ActionResult<int>> Post([FromForm] CreateLeaveTypeDto value)
        {
            var identifiant = await _mediator.Send(new CreateLeaveTypeCommand { CreateLeaveTypeDto = value });

            return Ok(identifiant);
        }

        // PUT api/<LeaveTypeController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<BaseCommandResponse>> Put(int id, [FromForm] LeaveTypeUpdateDto value)
        {
            var leaveType = await _mediator.Send(new UpdateLeaveTypeCommand(value));

            return Ok(leaveType);
        }

        // DELETE api/<LeaveTypeController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var leaveType = await _mediator.Send(new DeleteLeaveTypeCommand(id));

            return NoContent();
        }
    }
}
