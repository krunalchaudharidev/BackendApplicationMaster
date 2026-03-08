using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TaskModule.Data;
using TaskModule.Models;

namespace TaskModule.Tests;

public class StepLogicTests
{
    private TasksDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<TasksDbContext>()
            .Options;
        return new TasksDbContext(options);
    }

    public void ManualCompletion_RespectsOrder()
    {
        var db = CreateDb();
        var task = new TaskEntity { Id = Guid.NewGuid(), Title = "T", AssignedUserId = "u1" };
        var s1 = new StepEntity { Id = Guid.NewGuid(), TaskId = task.Id, Title = "s1", OrderIndex = 0, Required = true };
        var s2 = new StepEntity { Id = Guid.NewGuid(), TaskId = task.Id, Title = "s2", OrderIndex = 1, Required = true };
        task.Steps.Add(s1); task.Steps.Add(s2);
        db.Tasks.Add(task);
        db.SaveChanges();

        // try to complete s2
        var locked = task.Steps.Where(s => s.OrderIndex < s2.OrderIndex && s.Required).Any(s => s.Status != StepStatus.DONE);
        if (!locked) throw new Exception("Expected s2 to be locked until s1 is done");
    }
}
