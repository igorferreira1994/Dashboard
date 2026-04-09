namespace Dashboard.Domain.Interface
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TodoTask>> GetAllAsync(TaskStatus? status, string? responsible, DateTime? start, DateTime? end);
        Task<TodoTask?> GetByIdAsync(Guid id);
        Task AddAsync(TodoTask task);
        void Update(TodoTask task);
        void Delete(TodoTask task);
        Task<bool> SaveChangesAsync();
        Task<IEnumerable<object>> GetTasksByStatusReportAsync();
        Task<IEnumerable<object>> GetTasksByResponsibleReportAsync();
        Task<IEnumerable<TodoTask>> GetOverdueTasksAsync(); 
        Task<double> GetAverageCompletionTimeAsync(); 
    }
}
