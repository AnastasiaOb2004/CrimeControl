using Microsoft.AspNetCore.Mvc;
using PersonCriminalService.Models;
using PersonCriminalService.Repository;
using PersonCriminalService.Services;

namespace PersonCriminalService.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class PersonCriminalController : ControllerBase {
        private readonly PersonCriminalServiceLogic _service;

        public PersonCriminalController(PersonCriminalRepository repo) {
            _service = new PersonCriminalServiceLogic(repo);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) {
            var item = await _service.GetByIdAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PersonCriminal person) {
            var id = await _service.AddAsync(person);
            return Ok(new { id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PersonCriminal person) {
            person.IdCriminal = id;
            await _service.UpdateAsync(person);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
