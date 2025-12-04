using Microsoft.AspNetCore.Mvc;
using TallerInterview.Entity;

namespace TallerInterview.Controller;

[ApiController]
[Route("api/[controller]")] 
public class TasksController : ControllerBase
{
    
    [HttpGet]
    public Task<List<TaskEntity>> GetAllTasks()
    {
        try
        {
            var task =   new List<TaskEntity>
            {
                new()
                {
                    Id = "1",
                    Title = "Implement user authentication",
                    Completed = false
                },
                new()
                {
                    Id = "2",
                    Title = "Add user roles",
                    Completed = false
                }
            };
            
            return Task.FromResult(task);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    [HttpGet("{id}")]
    public Task<TaskEntity> GetTaskById(int id)
    {
        try
        {
            //var taks =  _taskService = _dbContext.taskRepository.GetById(id);
            var task = new TaskEntity
            {
                Id = id.ToString(),
                Title = "Implement user authentication",
                Completed = false
            };
            
            return Task.FromResult(task);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    [HttpPost]
    public Task<bool> AddTask(TaskEntity task)
    {
        try
        {
            Console.WriteLine("Task saved successfully");
            return Task.FromResult(true);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    [HttpPut("{id}")]
    public Task<bool> UpdateTask(string id, [FromBody] TaskEntity task)
    {
        try
        {
            return Task.FromResult(true);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}