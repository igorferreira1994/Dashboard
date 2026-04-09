using Dashboard.Application;
using Dashboard.Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Dashboard.Controllers
{   
    [ApiController]
    [Route("api/relatorios")]  
    public class ReportsController : ControllerBase
    {
        private readonly ITaskService _service;

        public ReportsController(ITaskService service)
        {
            _service = service;
        }

        [HttpGet("tarefas-por-status")]
        public async Task<IActionResult> GetByStatus() => Ok(await _service.GetTasksByStatusAsync());

        [HttpGet("tarefas-por-responsavel")]
        public async Task<IActionResult> GetByResponsible() => Ok(await _service.GetTasksByResponsibleAsync());

        [HttpGet("tarefas-atrasadas")]
        public async Task<IActionResult> GetOverdue() => Ok(await _service.GetOverdueTasksAsync());

        [HttpGet("tempo-medio-conclusao")]
        public async Task<IActionResult> GetAverageTime() => Ok(new { AverageTimeHours = await _service.GetAverageCompletionTimeAsync() });
    }
}
