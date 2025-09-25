using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementCore;
using TaskManagementCore.DbSet;
using TaskManagementCore.Enums;
using TaskManagementCore.Models;
using TaskManagementLogic.Dtos;
using TaskManagementLogic.IHelper;
using TaskManagementLogic.Service;

namespace TaskManagementLogic.Helper
{
    public class TaskManagementHelper: ITaskManagementHelper
    {
        private readonly ILogger<LogServices> _logger;
        private readonly TaskContext _context;
        public TaskManagementHelper(ILogger<LogServices> logger, TaskContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<Task_ApiReponse<IEnumerable<TaskItemResponseDto>>> GetTasksAsync(TasksStatus? status, string? search)
        {
            try
            {
                _logger.LogInformation("Fetching tasks with status: {Status}, search: {Search}", status, search);

                var query = _context.Tasks.AsQueryable();

                if (status.HasValue)
                    query = query.Where(t => t.Status == status.Value);

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(t => t.Title.Contains(search, StringComparison.OrdinalIgnoreCase));

                var tasks = await query.OrderBy(t => t.DueDate).Select(t => new TaskItemResponseDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    DueDate = t.DueDate,
                    DateCreated = t.DateCreated,
                    IsActive = t.IsActive,
                    Status = t.Status,
                    Priority = t.Priority
                }).ToListAsync();

                return Task_ApiReponse<IEnumerable<TaskItemResponseDto>>.CreateSuccessResponse(
                    data: tasks,
                    message: "Tasks retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching tasks");
                return Task_ApiReponse<IEnumerable<TaskItemResponseDto>>.CreateErrorResponse(
                    message: "Failed to retrieve tasks",
                    status: Constant.Response.ERROR,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        public async Task<Task_ApiReponse<TaskItemResponseDto>> GetTaskByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Fetching task with ID: {Id}", id);

                var task = await _context.Tasks.FindAsync(id);
                if (task == null)
                {
                    _logger.LogWarning("Task with ID {Id} not found", id);
                    return Task_ApiReponse<TaskItemResponseDto>.CreateErrorResponse(
                        message: "Task not found",
                        status: Constant.Response.NOTFOUND,
                        statusCode: StatusCodes.Status404NotFound
                    );
                }

                var response = new TaskItemResponseDto
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    DueDate = task.DueDate,
                    DateCreated = task.DateCreated,
                    IsActive = task.IsActive,
                    Status = task.Status,
                    Priority = task.Priority
                };

                return Task_ApiReponse<TaskItemResponseDto>.CreateSuccessResponse(
                    data: response,
                    message: "Task retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching task with ID {Id}", id);
                return Task_ApiReponse<TaskItemResponseDto>.CreateErrorResponse(
                    message: "Failed to retrieve task",
                    status: Constant.Response.ERROR,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        public async Task<Task_ApiReponse<TaskItemResponseDto>> CreateTaskAsync(TaskItemRequestDto request)
        {
            try
            {
                _logger.LogInformation("Creating new task with title: {Title}", request.Title);

                var task = new TaskItem
                {
                    Title = request.Title,
                    Description = request.Description,
                    DueDate = request.DueDate,
                    DateCreated = DateTime.Now,
                    IsActive = true, // Default for new tasks
                    Status = request.Status,
                    Priority = request.Priority
                };

                _context.Tasks.Add(task);
                await _context.SaveChangesAsync();

                var response = new TaskItemResponseDto
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    DueDate = task.DueDate,
                    DateCreated = task.DateCreated,
                    IsActive = task.IsActive,
                    Status = task.Status,
                    Priority = task.Priority
                };

                return Task_ApiReponse<TaskItemResponseDto>.CreateSuccessResponse(
                    data: response,
                    message: "Task created successfully",
                    statusCode: StatusCodes.Status201Created
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating task");
                return Task_ApiReponse<TaskItemResponseDto>.CreateErrorResponse(
                    message: "Failed to create task",
                    status: Constant.Response.ERROR,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        public async Task<Task_ApiReponse<object>> UpdateTaskAsync(int id, TaskItemRequestDto request)
        {
            try
            {
                _logger.LogInformation("Updating task with ID: {Id}", id);

                var task = await _context.Tasks.FindAsync(id);
                if (task == null)
                {
                    _logger.LogWarning("Task with ID {Id} not found", id);
                    return Task_ApiReponse<object>.CreateErrorResponse(
                        message: "Task not found",
                        status: Constant.Response.NOTFOUND,
                        statusCode: StatusCodes.Status404NotFound
                    );
                }

                task.Title = request.Title;
                task.Description = request.Description;
                task.DueDate = request.DueDate;
                task.Status = request.Status;
                task.Priority = request.Priority;
               
                _context.Entry(task).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Task_ApiReponse<object>.CreateSuccessResponse(
                    data: null,
                    message: "Task updated successfully",
                    statusCode: StatusCodes.Status204NoContent,
                    status: Constant.Response.NOCONTENT
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating task with ID {Id}", id);
                return Task_ApiReponse<object>.CreateErrorResponse(
                    message: "Failed to update task",
                    status: Constant.Response.ERROR,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        public async Task<Task_ApiReponse<object>> DeleteTaskAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting task with ID: {Id}", id);

                var task = await _context.Tasks.FindAsync(id);
                if (task == null)
                {
                    _logger.LogWarning("Task with ID {Id} not found", id);
                    return Task_ApiReponse<object>.CreateErrorResponse(
                        message: "Task not found",
                        status: Constant.Response.NOTFOUND,
                        statusCode: StatusCodes.Status404NotFound
                    );
                }

                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();

                return Task_ApiReponse<object>.CreateSuccessResponse(
                    data: null,
                    message: "Task deleted successfully",
                    statusCode: StatusCodes.Status204NoContent,
                    status: Constant.Response.NOCONTENT
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting task with ID {Id}", id);
                return Task_ApiReponse<object>.CreateErrorResponse(
                    message: "Failed to delete task",
                    status: Constant.Response.ERROR,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }
    }
}
