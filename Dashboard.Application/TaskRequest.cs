using Dashboard.Domain;

namespace Dashboard.Application
{
    public record TaskRequest(string Title, string Description, Priority Priority, string Responsible, DateTime DueDate);
}
