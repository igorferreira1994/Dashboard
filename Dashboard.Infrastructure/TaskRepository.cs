using Dashboard.Domain;
using Dashboard.Domain.Interface;
using Microsoft.EntityFrameworkCore;

using TaskStatus = Dashboard.Domain.TaskStatus;

namespace Dashboard.Infrastructure
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;
        public TaskRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<TodoTask>> GetAllAsync(TaskStatus? status, string? responsible, DateTime? start, DateTime? end)
        {
            var query = _context.Tasks.AsQueryable();
            if (status.HasValue) query = query.Where(t => t.Status == status);
            if (!string.IsNullOrEmpty(responsible)) query = query.Where(t => t.Responsible == responsible);
            return await query.ToListAsync();
        }

        public async Task<TodoTask?> GetByIdAsync(Guid id) => await _context.Tasks.FindAsync(id);
        public async Task AddAsync(TodoTask task) => await _context.Tasks.AddAsync(task);
        public void Update(TodoTask task) => _context.Tasks.Update(task);
        public void Delete(TodoTask task) => _context.Tasks.Remove(task);
        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;   
        public async Task<IEnumerable<object>> GetTasksByStatusReportAsync() =>
            await _context.Tasks.GroupBy(t => t.Status).Select(g => new { Status = g.Key.ToString(), Total = g.Count() }).ToListAsync();

        public async Task<IEnumerable<object>> GetTasksByResponsibleReportAsync() =>
            await _context.Tasks.GroupBy(t => t.Responsible).Select(g => new { Responsavel = g.Key, Total = g.Count() }).ToListAsync();
           
        public async Task<IEnumerable<TodoTask>> GetOverdueTasksAsync() =>
            await _context.Tasks.Where(t => t.DueDate < DateTime.UtcNow && t.Status != TaskStatus.Completed).ToListAsync();

        public async Task<double> GetAverageCompletionTimeAsync()
        {
            var completed = await _context.Tasks.Where(t => t.CompletedAt != null).ToListAsync();
            return completed.Any() ? completed.Average(t => (t.CompletedAt.Value - t.CreatedAt).TotalHours) : 0;
        }
    }
}
