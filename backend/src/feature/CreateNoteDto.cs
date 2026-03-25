using System.ComponentModel.DataAnnotations;

namespace Sokigo.Notes.Application.MaintenanceNotes.Dto;

public class CreateNoteDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    [RegularExpression("^(open|resolved)$")]
    public string Status { get; set; } = "open";
}
