using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementCore.Enums;

namespace TaskManagementLogic.Dtos
{
    public class TaskItemResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsActive { get; set; }
        public TasksStatus Status { get; set; }
        public TaskPriority Priority { get; set; }
    }
}
