using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskModule.Data;
using TaskModule.Models;

namespace TaskModule.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StepsController : ControllerBase
{
    private readonly TasksDbContext _db;

    public StepsController(TasksDbContext db) => _db = db;

    [HttpPost("{id}/complete")]
    public async Task<IActionResult> CompleteStep(Guid id)
    {
        var step = await _db.Steps.Include(s => s.Task).ThenInclude(t => t.Steps).FirstOrDefaultAsync(s => s.Id == id);
        if (step == null) return NotFound();
        if (step.Type != StepType.Manual) return BadRequest(new { error = "Step is not manual" });

        var allSteps = step.Task!.Steps;
        var locked = allSteps.Where(s => s.OrderIndex < step.OrderIndex && s.Required).Any(s => s.Status != StepStatus.DONE);
        if (locked) return Forbid();

        step.Status = StepStatus.DONE;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/force/{status}")]
    public async Task<IActionResult> ForceStep(Guid id, string status)
    {
        var step = await _db.Steps.FindAsync(id);
        if (step == null) return NotFound();
        if (Enum.TryParse<StepStatus>(status, true, out var st))
        {
            step.Status = st;
            await _db.SaveChangesAsync();
            return NoContent();
        }
        return BadRequest();
    }

    [HttpPost]
    public async Task<IActionResult> CreateStep([FromBody] StepEntity step)
    {
        step.Id = Guid.NewGuid();
        _db.Steps.Add(step);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = step.Id }, step);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var s = await _db.Steps.FindAsync(id);
        if (s == null) return NotFound();
        return Ok(s);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStep(Guid id, [FromBody] StepEntity updated)
    {
        var s = await _db.Steps.FindAsync(id);
        if (s == null) return NotFound();
        s.Title = updated.Title;
        s.Description = updated.Description;
        s.Icon = updated.Icon;
        s.Type = updated.Type;
        s.OrderIndex = updated.OrderIndex;
        s.Required = updated.Required;
        s.ModuleName = updated.ModuleName;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStep(Guid id)
    {
        var s = await _db.Steps.FindAsync(id);
        if (s == null) return NotFound();
        _db.Steps.Remove(s);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
