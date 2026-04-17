using Application.Common.DTOs;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LTShop232.API.Controllers
{
    [Authorize(Roles = "ADMIN")]
    [ApiController]
    [Route("api/[controller]")]
    public class CpuController : ControllerBase
    {
        private readonly ICpuService _service;

        public CpuController(ICpuService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cpu = await _service.GetByIdAsync(id);
            if (cpu == null) return NotFound();

            return Ok(cpu);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CpuDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById),
                new { id = created.CpuId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CpuDto dto)
        {
            if (id != dto.CpuId)
                return BadRequest();

            var success = await _service.UpdateAsync(dto);
            if (!success) return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();

            return NoContent();
        }
    }
}
