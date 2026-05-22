using ERPEmployeeAPI.DTOs;
using ERPEmployeeAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERPEmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/technology")]
    public class TechnologyController : ControllerBase
    {
        private readonly ITechnologyService _service;

        public TechnologyController(ITechnologyService service)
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
            var tech = await _service.GetByIdAsync(id);
            if (tech == null) return NotFound();
            return Ok(tech);
        }

        [HttpPost]
        [Authorize(Roles = "HR")]
        public async Task<IActionResult> Create(TechnologyDto dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }




        [HttpPut("{id}")]
        [Authorize(Roles = "HR")]
        public async Task<IActionResult> Update(int id, TechnologyDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok("Updated successfully");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "HR")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok("Deleted successfully");
        }
    }
}
