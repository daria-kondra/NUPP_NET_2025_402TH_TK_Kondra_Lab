using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using StadiumSystem.Common;
using StadiumSystem.REST.Models;

namespace StadiumSystem.REST.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitorsController : ControllerBase
    {
        private readonly ICrudServiceAsync<Visitor> _service;

        public VisitorsController(ICrudServiceAsync<Visitor> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VisitorDto>>> GetAll()
        {
            var items = await _service.ReadAllAsync();
            var dtos = items.Select(v => new VisitorDto { Id = v.Id, Name = v.Name, Email = v.Email });
            return Ok(dtos);
        }

        [HttpPost]
        public async Task<ActionResult> Create(CreateVisitorDto dto)
        {
            var visitor = new Visitor(dto.Name, dto.Age) { Email = dto.Email };

            await _service.CreateAsync(visitor);
            await _service.SaveAsync();

            return Created("", new { id = visitor.Id });
        }
    }
}