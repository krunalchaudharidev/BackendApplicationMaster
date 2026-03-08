using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskModule.Models;

public enum StepStatus { OPEN, DONE }
public enum StepType { Manual, Automated }

public class StepEntity
{
    [Key]
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
    public TaskEntity? Task { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }

    public StepStatus Status { get; set; } = StepStatus.OPEN;
    public StepType Type { get; set; } = StepType.Manual;
    public int OrderIndex { get; set; }
    public bool Required { get; set; } = true;

    public string? ModuleName { get; set; } // for automated step matching
}
