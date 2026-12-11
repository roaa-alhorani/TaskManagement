using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.DbContexts;
using TaskManagement.Dtos.Tasks;
using TaskManagement.Enums;
// "Task" is also a class in System.Threading.Tasks, so an alias is used to avoid the conflict
using TaskModel = TaskManagement.Models.Task;
using System.Security.Claims;

namespace TaskManagement.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly TaskManagementContext _dbContext;
        public TasksController(TaskManagementContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Returns all the tasks of the logged-in user, filtered by Title or StatusId
        [HttpGet("GetByCriteria")]
        public IActionResult GetByCriteria([FromQuery] SearchTaskDto searchTaskDto)
        {
            try
            {
                // Extracted From Token
                var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var data = from task in _dbContext.Tasks
                           from status in _dbContext.Lookups.Where(x => x.Id == task.StatusId).DefaultIfEmpty()
                           where
                               task.UserId == userId &&
                               (searchTaskDto.Title == null || task.Title.ToUpper().Contains(searchTaskDto.Title.ToUpper())) &&
                               (searchTaskDto.StatusId == null || task.StatusId == searchTaskDto.StatusId)
                           orderby task.Id descending
                           select new TaskDto
                           {
                               Id = task.Id,
                               Title = task.Title,
                               Description = task.Description,
                               FromDate = task.FromDate,
                               ToDate = task.ToDate,
                               StatusId = task.StatusId,
                               StatusName = status.Name
                           };

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception(ex.Message));
            }
        }

        // Returns a single task (only if it is owned by the logged-in user)
        [HttpGet("GetById/{id:long}")]
        public IActionResult GetById(long id)
        {
            try
            {
                var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var task = _dbContext.Tasks.FirstOrDefault(x => x.Id == id);
                if (task == null)
                {
                    return NotFound(new Exception("Task Not Found"));
                }

                if (task.UserId != userId)
                {
                    return BadRequest(new Exception("This Task Is Assigned To Another User"));
                }

                var data = new TaskDto
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    FromDate = task.FromDate,
                    ToDate = task.ToDate,
                    StatusId = task.StatusId,
                    StatusName = _dbContext.Lookups.Where(x => x.Id == task.StatusId).Select(x => x.Name).FirstOrDefault()
                };

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception(ex.Message));
            }
        }

        [HttpPost("Add")]
        public IActionResult Add([FromBody] SaveTaskDto taskDto)
        {
            try
            {
                var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var error = Validate(taskDto);
                if (error != null)
                {
                    return BadRequest(new Exception(error));
                }

                var task = new TaskModel
                {
                    Id = 0,
                    Title = taskDto.Title,
                    Description = taskDto.Description,
                    FromDate = taskDto.FromDate,
                    ToDate = taskDto.ToDate,
                    StatusId = taskDto.StatusId,
                    UserId = userId
                };

                _dbContext.Tasks.Add(task);
                _dbContext.SaveChanges();

                return Ok(task.Id);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception(ex.Message));
            }
        }

        [HttpPut("Update")]
        public IActionResult Update([FromBody] SaveTaskDto taskDto)
        {
            try
            {
                var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var task = _dbContext.Tasks.FirstOrDefault(x => x.Id == taskDto.Id);
                if (task == null)
                {
                    return NotFound(new Exception("Task Not Found"));
                }

                if (task.UserId != userId)
                {
                    return BadRequest(new Exception("This Task Is Assigned To Another User"));
                }

                var error = Validate(taskDto);
                if (error != null)
                {
                    return BadRequest(new Exception(error));
                }

                task.Title = taskDto.Title;
                task.Description = taskDto.Description;
                task.FromDate = taskDto.FromDate;
                task.ToDate = taskDto.ToDate;
                task.StatusId = taskDto.StatusId;

                _dbContext.SaveChanges();

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception(ex.Message));
            }
        }

        [HttpDelete("Delete/{id:long}")]
        public IActionResult Delete(long id)
        {
            try
            {
                var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var task = _dbContext.Tasks.FirstOrDefault(x => x.Id == id);
                if (task == null)
                {
                    return NotFound(new Exception("Task Not Found"));
                }

                if (task.UserId != userId)
                {
                    return BadRequest(new Exception("This Task Is Assigned To Another User"));
                }

                _dbContext.Tasks.Remove(task);
                _dbContext.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception(ex.Message));
            }
        }

        // Shared validation of Add and Update
        private string? Validate(SaveTaskDto taskDto)
        {
            if (string.IsNullOrWhiteSpace(taskDto.Title))
            {
                return "Title Is Required";
            }

            // FromDate <= ToDate
            if (taskDto.FromDate > taskDto.ToDate)
            {
                return "From Date Must Be Before Or Equal To Date";
            }

            // The status must be one of the task statuses lookups
            var isStatus = _dbContext.Lookups.Any(x =>
                x.Id == taskDto.StatusId &&
                x.MajorCode == (int)LookupsMajorCodes.TaskStatuses &&
                x.MinorCode != 0);
            if (!isStatus)
            {
                return "Invalid Status";
            }

            return null;
        }
    }
}
