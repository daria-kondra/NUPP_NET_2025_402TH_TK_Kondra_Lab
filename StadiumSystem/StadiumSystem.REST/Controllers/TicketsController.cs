using System;                       
using System.Collections.Generic;   
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using StadiumSystem.Common;
using StadiumSystem.REST.Models;

namespace StadiumSystem.REST.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly ICrudServiceAsync<TicketBase> _service;

        public TicketsController(ICrudServiceAsync<TicketBase> service)
        {
            _service = service;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<TicketDto>>> GetAll()
        {
            var tickets = await _service.ReadAllAsync();
            var dtos = tickets.Select(t => new TicketDto
            {
                Id = t.Id,
                EventName = t.EventName,
                Price = t.Price,
                Type = t is VipTicket ? "VIP" : "Standard",
                Details = t is StandardTicket s ? $"S:{s.Sector}/R:{s.Row}" : ((VipTicket)t).LoungeName
            });
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<TicketDto>> GetById(Guid id)
        {
            var t = await _service.ReadAsync(id);
            if (t == null) return NotFound(); 

            var dto = new TicketDto
            {
                Id = t.Id,
                EventName = t.EventName,
                Price = t.Price,
                Type = t is VipTicket ? "VIP" : "Standard"
            };
            return Ok(dto);
        }

        [HttpPost]
        [Authorize(Roles = "User,Manager,Admin")]
        public async Task<ActionResult> Create(CreateTicketDto dto)
        {
            TicketBase newTicket;

            if (dto.IsVip)
            {
                newTicket = new VipTicket(dto.EventName, dto.Price, dto.LoungeName ?? "Default Lounge");
            }
            else
            {
                newTicket = new StandardTicket(dto.EventName, dto.Price, dto.Sector ?? "A", dto.Row, dto.Seat);
            }

            await _service.CreateAsync(newTicket);
            await _service.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = newTicket.Id }, newTicket.Id);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ticket = await _service.ReadAsync(id);
            if (ticket == null) return NotFound();

            await _service.RemoveAsync(ticket);
            await _service.SaveAsync();

            return NoContent(); 
        }
    }
}