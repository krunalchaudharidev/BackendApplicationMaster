using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskModule.Data;
using TaskModule.Models;

namespace TaskModule.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly TasksDbContext _db;

    public EventsController(TasksDbContext db) => _db = db;

    public class ModuleEntryDto { public string ModuleName { get; set; } = string.Empty; public string UserId { get; set; } = string.Empty; }

    [HttpPost("module_entry_created")]
    public async Task<IActionResult> OnModuleEntry([FromBody] ModuleEntryDto dto)
    {
        // find the first OPEN automated step for the user and module
        var step = await _db.Steps.Include(s => s.Task)
            .Where(s => s.Type == StepType.Automated && s.ModuleName == dto.ModuleName && s.Status == StepStatus.OPEN && s.Task.AssignedUserId == dto.UserId)
            .OrderBy(s => s.OrderIndex)
            .FirstOrDefaultAsync();

        if (step == null) return NotFound();

        // validate sequence
        var allSteps = await _db.Steps.Where(s => s.TaskId == step.TaskId).ToListAsync();
        var locked = allSteps.Where(s => s.OrderIndex < step.OrderIndex && s.Required).Any(s => s.Status != StepStatus.DONE);
        if (locked) return Forbid();

        step.Status = StepStatus.DONE;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
