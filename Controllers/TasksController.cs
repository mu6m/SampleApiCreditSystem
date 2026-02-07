using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ApiNet.DTOs;
using ApiNet.Services;

namespace ApiNet.Controllers;

[ApiController, Route("api/tasks"), Authorize]
public class TasksController(ITaskService tasks) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<ActionResult<List<TaskResponse>>> GetTasks() => Ok(await tasks.GetTasksAsync(UserId));

    [HttpPost]
    public async Task<ActionResult> CreateTask()
    {
        var task = await tasks.CreateTaskAsync(UserId);
        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskResponse>> GetTask(Guid id)
    {
        var task = await tasks.GetTaskAsync(id, UserId);
        return task == null ? NotFound() : Ok(task);
    }

    [HttpPost("{id}/execute")]
    public async Task<ActionResult<TaskResponse>> ExecuteTask(Guid id)
    {
        try { return Accepted(await tasks.ExecuteTaskAsync(id, UserId)); }
        catch (InvalidOperationException ex) { return NotFound(new { error = ex.Message }); }
    }
}
