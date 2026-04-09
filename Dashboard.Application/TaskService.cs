using Dashboard.Application.Interface;
using Dashboard.Domain;
using Dashboard.Domain.Interface;
using TaskStatus = Dashboard.Domain.TaskStatus;

namespace Dashboard.Application
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository) => _repository = repository;

        public async Task<IEnumerable<TaskResponse>> GetFilteredAsync(TaskStatus? status, string? responsible, DateTime? start, DateTime? end)
        {
            var tasks = await _repository.GetAllAsync(status, responsible, start, end);
            return tasks.Select(MapToResponse);
        }

        public async Task<TaskResponse?> GetByIdAsync(Guid id)
        {
            var task = await _repository.GetByIdAsync(id);
            return task == null ? null : MapToResponse(task);
        }

        public async Task<TaskResponse> CreateAsync(TaskRequest request)
        {
            var task = new TodoTask(request.Title, request.Description, request.Priority, request.Responsible, request.DueDate);
            await _repository.AddAsync(task);
            await _repository.SaveChangesAsync();
            return MapToResponse(task);
        }

        public async Task<bool> UpdateAsync(Guid id, TaskRequest request)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return false;
            task.Update(request.Title, request.Description, request.Priority, request.Responsible, request.DueDate);
            _repository.Update(task);
            return await _repository.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return false;
            _repository.Delete(task);
            return await _repository.SaveChangesAsync();
        }

        public async Task<bool> CompleteTaskAsync(Guid id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return false;
            task.MarkAsCompleted();
            _repository.Update(task);
            return await _repository.SaveChangesAsync();
        }

        public async Task<IEnumerable<object>> GetTasksByStatusAsync() => await _repository.GetTasksByStatusReportAsync();
        public async Task<IEnumerable<object>> GetTasksByResponsibleAsync() => await _repository.GetTasksByResponsibleReportAsync();
        public async Task<IEnumerable<TaskResponse>> GetOverdueTasksAsync() => (await _repository.GetOverdueTasksAsync()).Select(MapToResponse);
        public async Task<double> GetAverageCompletionTimeAsync() => await _repository.GetAverageCompletionTimeAsync();

        private TaskResponse MapToResponse(TodoTask t) =>
            new TaskResponse(t.Id, t.Title, t.Description, t.Status.ToString(), t.Priority.ToString(), t.Responsible, t.CreatedAt, t.DueDate, t.CompletedAt);
    }
}
