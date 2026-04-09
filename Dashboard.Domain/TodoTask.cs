namespace Dashboard.Domain
{
    public class TodoTask
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public TaskStatus Status { get; private set; }
        public Priority Priority { get; private set; }
        public string Responsible { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime DueDate { get; private set; }
        public DateTime? CompletedAt { get; private set; }
       
        public TodoTask(string title, string description, Priority priority, string responsible, DateTime dueDate)
        {
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            Priority = priority;
            Responsible = responsible;
            DueDate = dueDate;
            Status = TaskStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }
        
        public void Update(string title, string description, Priority priority, string responsible, DateTime dueDate)
        {
            Title = title;
            Description = description;
            Priority = priority;
            Responsible = responsible;
            DueDate = dueDate;
        }
        
        public void MarkAsCompleted()
        {
            Status = TaskStatus.Completed;
            CompletedAt = DateTime.UtcNow;
        }
    }
}