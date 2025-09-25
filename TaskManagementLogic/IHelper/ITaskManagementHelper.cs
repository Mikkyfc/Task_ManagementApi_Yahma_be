using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementCore.Enums;
using TaskManagementLogic.Dtos;

namespace TaskManagementLogic.IHelper
{
    public interface ITaskManagementHelper
    {
        Task<Task_ApiReponse<TaskItemResponseDto>> CreateTaskAsync(TaskItemRequestDto request);
        Task<Task_ApiReponse<object>> DeleteTaskAsync(int id);
        Task<Task_ApiReponse<TaskItemResponseDto>> GetTaskByIdAsync(int id);
        Task<Task_ApiReponse<IEnumerable<TaskItemResponseDto>>> GetTasksAsync(TasksStatus? status, string? search);
        Task<Task_ApiReponse<object>> UpdateTaskAsync(int id, TaskItemRequestDto request);
    }
}
