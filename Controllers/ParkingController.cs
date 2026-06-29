using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingManagement.Services;
using ParkingManagement.Exceptions;
using ParkingManagement.DTOs;
using ParkingManagement.Mappers;

namespace ParkingManagement.Controllers{
    [ApiController]
    [Route("api/[controller]")]
    public class ParkingController: ControllerBase{
        private readonly IParkingService _parkingService;

        public ParkingController(IParkingService parkingService){
            _parkingService = parkingService;
        }

        [Authorize]
        [HttpPost("park")]
        public async Task<ActionResult<ParkingTicketResponseDto>> Park([FromBody] ParkVehicleRequestDto vehicleDto){
            
            
            var ticket = await _parkingService.IssueTicketAsync(vehicleDto);
            return CreatedAtAction(nameof(GetTicket), new { ticketId = ticket.TicketId }, ticket);

        }

        [Authorize]
        [HttpPut("exit/{ticketId}")]
        public async Task<IActionResult> Exit(int ticketId){
           
            return Ok(await _parkingService.ProcessExitAsync(ticketId));
            
        }
        

        [HttpGet("active")]
        public async Task<IActionResult> GetActive([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10){
            var tickets = await _parkingService.GetActiveTicketsAsync(pageNumber, pageSize);
            return Ok(tickets);
        }

        [HttpGet("ticket/{ticketId}")]
        public async Task<IActionResult> GetTicket(int ticketId)
        {
            var ticket = await _parkingService.GetTicketByIdAsync(ticketId);
            return Ok(ticket);
        }

        [HttpGet("history/{licensePlate}")]
        public async Task<IActionResult> GetHistory(string licensePlate)
        {
            var tickets = await _parkingService.GetTicketsByLicensePlateAsync(licensePlate);
            return Ok(tickets);
        }

    }
}


