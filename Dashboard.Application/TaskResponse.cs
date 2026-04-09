namespace Dashboard.Application
{
    public record TaskResponse(Guid Id, string Title, string Description, string Status, string Priority, string Responsible, DateTime CreatedAt, DateTime DueDate, DateTime? CompletedAt);
}
