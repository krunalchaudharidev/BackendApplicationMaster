using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskModule.Models;

public enum TaskStatus { OPEN, DONE }

public class TaskEntity
{
    [Key]
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public string? AssignedUserId { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.OPEN;

    public List<StepEntity> Steps { get; set; } = new();
}
