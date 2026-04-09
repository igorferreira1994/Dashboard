using Dashboard.Application;
using Dashboard.Application.Interface;
using Microsoft.AspNetCore.Mvc;
using TaskStatus = Dashboard.Domain.TaskStatus;

namespace Dashboard.Controllers
{  
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;
        public TasksController(ITaskService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] TaskStatus? status, [FromQuery] string? res)
            => Ok(await _service.GetFilteredAsync(status, res, null, null)); // Corrigido de GetAllAsync para GetFilteredAsync

        [HttpPost]
        public async Task<IActionResult> Create(TaskRequest req)
            => Ok(await _service.CreateAsync(req));

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, TaskRequest req)
            => await _service.UpdateAsync(id, req) ? NoContent() : NotFound();

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
            => await _service.DeleteAsync(id) ? NoContent() : NotFound();

        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> Complete(Guid id)
            => await _service.CompleteTaskAsync(id) ? NoContent() : NotFound();
    }
}
