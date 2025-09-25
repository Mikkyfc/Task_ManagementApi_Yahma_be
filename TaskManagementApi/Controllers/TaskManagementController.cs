using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagementCore;
using TaskManagementCore.Enums;
using TaskManagementLogic.Dtos;
using TaskManagementLogic.Helper;
using TaskManagementLogic.IHelper;
using TaskManagementLogic.Service;

namespace TaskManagementApi.Controllers
{
    [Route("api/tasks")]
    [ApiController]
    public class TaskManagementController : BaseController
    {
        private readonly ITaskManagementHelper _taskManagementHelper;
        private readonly ILogger<LogServices> _logger;
        public TaskManagementController(ITaskManagementHelper taskManagementHelper, ILogger<LogServices> logger)
        {
            _taskManagementHelper = taskManagementHelper;
            _logger = logger;
        }

        // GET: api/tasks/get-all-task?status=Pending&search=project
        [ProducesResponseType(typeof(Task_ApiReponse<IEnumerable<TaskItemResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Task_ApiReponse<IEnumerable<TaskItemResponseDto>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Task_ApiReponse<IEnumerable<TaskItemResponseDto>>), StatusCodes.Status500InternalServerError)]
        [HttpGet("get-all-task")]
        public async Task<IActionResult> GetTasks([FromQuery] TasksStatus? status, [FromQuery] string? search)
        {
            _logger.LogInformation($"Received request to get tasks with status: {status}, search: {search}");
            try
            {
                var result = await _taskManagementHelper.GetTasksAsync(status, search);
                return Result(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing get tasks request");
                var response = Task_ApiReponse<IEnumerable<TaskItemResponseDto>>.CreateErrorResponse(
                    message: $"An unexpected error occurred [01]: {ex.Message}",
                    status: Constant.Response.SYSTEM_ERROR,
                    statusCode: StatusCodes.Status500InternalServerError
                );
                return Result(response, RESPONSES_STATUS_ENUM.InternalServerError);
            }
        }

        // GET: api/tasks/get-task/5
        [ProducesResponseType(typeof(Task_ApiReponse<TaskItemResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Task_ApiReponse<TaskItemResponseDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Task_ApiReponse<TaskItemResponseDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Task_ApiReponse<TaskItemResponseDto>), StatusCodes.Status500InternalServerError)]
        [HttpGet("get-task/{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            _logger.LogInformation($"Received request to get task with ID: {id}");
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid task ID: {Id}", id);
                    var response = Task_ApiReponse<TaskItemResponseDto>.CreateErrorResponse(
                        message: "Invalid task ID",
                        status: Constant.Response.INVALID,
                        statusCode: StatusCodes.Status400BadRequest
                    );
                    return Result(response, RESPONSES_STATUS_ENUM.BadRequest);
                }

                var result = await _taskManagementHelper.GetTaskByIdAsync(id);
                return Result(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing get task request for ID: {Id}", id);
                var response = Task_ApiReponse<TaskItemResponseDto>.CreateErrorResponse(
                    message: $"An unexpected error occurred [02]: {ex.Message}",
                    status: Constant.Response.SYSTEM_ERROR,
                    statusCode: StatusCodes.Status500InternalServerError
                );
                return Result(response, RESPONSES_STATUS_ENUM.InternalServerError);
            }
        }

        // POST: api/tasks/create-task
        [ProducesResponseType(typeof(Task_ApiReponse<TaskItemResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(Task_ApiReponse<TaskItemResponseDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Task_ApiReponse<TaskItemResponseDto>), StatusCodes.Status500InternalServerError)]
        [HttpPost("create-task")]
        public async Task<IActionResult> CreateTask([FromBody] TaskItemRequestDto request)
        {
            _logger.LogInformation($"Received request to create task with title: {request?.Title}");
            try
            {
                if (request == null)
                {
                    _logger.LogWarning("Create task request body is null.");
                    var response = Task_ApiReponse<TaskItemResponseDto>.CreateErrorResponse(
                        message: "Request body is null",
                        status: Constant.Response.INVALID,
                        statusCode: StatusCodes.Status400BadRequest
                    );
                    return Result(response, RESPONSES_STATUS_ENUM.BadRequest);
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    _logger.LogWarning("Invalid request data: {Errors}", string.Join("; ", errors));
                    var response = Task_ApiReponse<TaskItemResponseDto>.CreateErrorResponse(
                        message: string.Join("; ", errors),
                        status: Constant.Response.INVALID,
                        statusCode: StatusCodes.Status400BadRequest
                    );
                    return Result(response, RESPONSES_STATUS_ENUM.BadRequest);
                }

                var result = await _taskManagementHelper.CreateTaskAsync(request);
                if (!result.Success)
                    return Result(result);

                return CreatedAtAction(nameof(GetTask), new { id = result.Data.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing create task request for title: {Title}", request?.Title);
                var response = Task_ApiReponse<TaskItemResponseDto>.CreateErrorResponse(
                    message: $"An unexpected error occurred [03]: {ex.Message}",
                    status: Constant.Response.SYSTEM_ERROR,
                    statusCode: StatusCodes.Status500InternalServerError
                );
                return Result(response, RESPONSES_STATUS_ENUM.InternalServerError);
            }
        }

        // PUT: api/tasks/update/5
        [ProducesResponseType(typeof(Task_ApiReponse<object>), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(Task_ApiReponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Task_ApiReponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Task_ApiReponse<object>), StatusCodes.Status500InternalServerError)]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] TaskItemRequestDto request)
        {
            _logger.LogInformation($"Received request to update task with ID: {id}, title: {request?.Title}");
            try
            {
                if (request == null)
                {
                    _logger.LogWarning("Update task request body is null.");
                    var response = Task_ApiReponse<object>.CreateErrorResponse(
                        message: "Request body is null",
                        status: Constant.Response.INVALID,
                        statusCode: StatusCodes.Status400BadRequest
                    );
                    return Result(response, RESPONSES_STATUS_ENUM.BadRequest);
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    _logger.LogWarning("Invalid request data: {Errors}", string.Join("; ", errors));
                    var response = Task_ApiReponse<object>.CreateErrorResponse(
                        message: string.Join("; ", errors),
                        status: Constant.Response.INVALID,
                        statusCode: StatusCodes.Status400BadRequest
                    );
                    return Result(response, RESPONSES_STATUS_ENUM.BadRequest);
                }

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid task ID: {Id}", id);
                    var response = Task_ApiReponse<object>.CreateErrorResponse(
                        message: "Invalid task ID",
                        status: Constant.Response.INVALID,
                        statusCode: StatusCodes.Status400BadRequest
                    );
                    return Result(response, RESPONSES_STATUS_ENUM.BadRequest);
                }

                var result = await _taskManagementHelper.UpdateTaskAsync(id, request);
                return Result(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing update task request for ID: {Id}", id);
                var response = Task_ApiReponse<object>.CreateErrorResponse(
                    message: $"An unexpected error occurred [04]: {ex.Message}",
                    status: Constant.Response.SYSTEM_ERROR,
                    statusCode: StatusCodes.Status500InternalServerError
                );
                return Result(response, RESPONSES_STATUS_ENUM.InternalServerError);
            }
        }

        // DELETE: api/tasks/delete/5
        [ProducesResponseType(typeof(Task_ApiReponse<object>), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(Task_ApiReponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Task_ApiReponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Task_ApiReponse<object>), StatusCodes.Status500InternalServerError)]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            _logger.LogInformation($"Received request to delete task with ID: {id}");
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid task ID: {Id}", id);
                    var response = Task_ApiReponse<object>.CreateErrorResponse(
                        message: "Invalid task ID",
                        status: Constant.Response.INVALID,
                        statusCode: StatusCodes.Status400BadRequest
                    );
                    return Result(response, RESPONSES_STATUS_ENUM.BadRequest);
                }

                var result = await _taskManagementHelper.DeleteTaskAsync(id);
                return Result(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing delete task request for ID: {Id}", id);
                var response = Task_ApiReponse<object>.CreateErrorResponse(
                    message: $"An unexpected error occurred [05]: {ex.Message}",
                    status: Constant.Response.SYSTEM_ERROR,
                    statusCode: StatusCodes.Status500InternalServerError
                );
                return Result(response, RESPONSES_STATUS_ENUM.InternalServerError);
            }
        }
    }
}
