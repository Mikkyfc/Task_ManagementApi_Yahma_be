using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementCore.DbSet;
using TaskManagementCore.Enums;
using TaskManagementCore.Models;

namespace TaskManagementLogic.Service
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider services)
        {
            var logger = services.GetRequiredService<ILogger<LogServices>>();
            var context = services.GetRequiredService<TaskContext>();

            try
            {
                logger.LogInformation("Location: SeedData, Initiating task data seeding");

                // Check if any tasks already exist to avoid duplicates
                if (!await context.Tasks.AnyAsync())
                {
                    var tasks = new[]
                    {
                        new TaskItem
                        {
                            Id = 1,
                            Title = "Complete project proposal",
                            Description = "Draft and submit proposal",
                            DueDate = DateTime.Now.AddDays(2),
                            DateCreated = DateTime.Now,
                            IsActive = true,
                            Status = TasksStatus.Pending,
                            Priority = TaskPriority.High
                        },
                        new TaskItem
                        {
                            Id = 2,
                            Title = "Team meeting",
                            Description = "Weekly sync",
                            DueDate = DateTime.Now.AddDays(1),
                            DateCreated = DateTime.Now,
                            IsActive = true,
                            Status = TasksStatus.InProgress,
                            Priority = TaskPriority.Medium
                        }
                    };

                    context.Tasks.AddRange(tasks);
                    await context.SaveChangesAsync();
                    logger.LogInformation("Location: SeedData, Task data seeding completed successfully");
                }
                else
                {
                    logger.LogInformation("Location: SeedData, Task data already exists, skipping seeding");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Location: SeedData, Error seeding task data");
                throw; // Rethrow to allow caller to handle
            }
        }
    }
}
