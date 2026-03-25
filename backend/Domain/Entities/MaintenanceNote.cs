namespace Sokigo.Notes.Domain.Entities;

public class MaintenanceNote
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "open";
    public DateTime CreatedAt { get; set; }
}
