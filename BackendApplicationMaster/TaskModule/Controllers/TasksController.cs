using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskModule.Data;
using TaskModule.Models;

namespace TaskModule.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TasksDbContext _db;

    public TasksController(TasksDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAssigned([FromQuery] string userId)
    {
        var tasks = await _db.Tasks.Include(t => t.Steps).Where(t => t.AssignedUserId == userId).ToListAsync();

        var result = tasks.Select(t => new
        {
            t.Id,
            t.Title,
            t.Description,
            t.Icon,
            t.Status,
            Steps = t.Steps.OrderBy(s => s.OrderIndex).Select(s => new
            {
                s.Id,
                s.Title,
                s.Description,
                s.Icon,
                s.Status,
                s.Type,
                s.OrderIndex,
                s.Required,
                Locked = IsLocked(s, t.Steps)
            })
        });

        return Ok(result);
    }

    private bool IsLocked(StepEntity step, List<StepEntity> allSteps)
    {
        var preceding = allSteps.Where(s => s.OrderIndex < step.OrderIndex && s.Required).ToList();
        return preceding.Any(p => p.Status != StepStatus.DONE);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] TaskEntity task)
    {
        task.Id = Guid.NewGuid();
        if (task.Steps != null)
        {
            int idx = 0;
            foreach (var s in task.Steps)
            {
                s.Id = Guid.NewGuid();
                s.TaskId = task.Id;
                s.OrderIndex = idx++;
            }
        }

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var t = await _db.Tasks.Include(t => t.Steps).FirstOrDefaultAsync(t => t.Id == id);
        if (t == null) return NotFound();
        return Ok(t);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(Guid id, [FromBody] TaskEntity updated)
    {
        var t = await _db.Tasks.Include(t => t.Steps).FirstOrDefaultAsync(t => t.Id == id);
        if (t == null) return NotFound();
        t.Title = updated.Title;
        t.Description = updated.Description;
        t.Icon = updated.Icon;
        t.AssignedUserId = updated.AssignedUserId;
        t.Status = updated.Status;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var t = await _db.Tasks.FindAsync(id);
        if (t == null) return NotFound();
        _db.Tasks.Remove(t);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/force/{status}")]
    public async Task<IActionResult> ForceStatus(Guid id, string status)
    {
        var t = await _db.Tasks.Include(t => t.Steps).FirstOrDefaultAsync(t => t.Id == id);
        if (t == null) return NotFound();
        if (Enum.TryParse<TaskModule.Models.TaskStatus>(status, true, out var st))
        {
            t.Status = st;
            foreach (var s in t.Steps)
                s.Status = st == TaskModule.Models.TaskStatus.DONE ? StepStatus.DONE : StepStatus.OPEN;
            await _db.SaveChangesAsync();
            return NoContent();
        }
        return BadRequest();
    }
}
