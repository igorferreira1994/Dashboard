using TaskStatus = Dashboard.Domain.TaskStatus;

namespace Dashboard.Application.Interface
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponse>> GetFilteredAsync(TaskStatus? status, string? responsible, DateTime? start, DateTime? end);
        Task<TaskResponse?> GetByIdAsync(Guid id);
        Task<TaskResponse> CreateAsync(TaskRequest request);
        Task<bool> UpdateAsync(Guid id, TaskRequest request);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> CompleteTaskAsync(Guid id);
        Task<IEnumerable<object>> GetTasksByStatusAsync();
        Task<IEnumerable<object>> GetTasksByResponsibleAsync();
        Task<IEnumerable<TaskResponse>> GetOverdueTasksAsync();
        Task<double> GetAverageCompletionTimeAsync();
    }
}