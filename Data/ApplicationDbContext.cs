using Microsoft.EntityFrameworkCore;
using TaskManager.Models;

namespace TaskManager.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed some initial data
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    Id = 1,
                    Title = "Welcome to Task Manager",
                    Description = "This is a demo task. Feel free to edit or delete it!",
                    DueDate = DateTime.Now.AddDays(3),
                    Priority = TaskPriority.Medium,
                    Status = Models.TaskStatus.NotStarted,
                    CreatedAt = DateTime.Now
                },
                new TaskItem
                {
                    Id = 2,
                    Title = "Complete project documentation",
                    Description = "Write comprehensive documentation for the project",
                    DueDate = DateTime.Now.AddDays(7),
                    Priority = TaskPriority.High,
                    Status = Models.TaskStatus.InProgress,
                    CreatedAt = DateTime.Now
                },
                new TaskItem
                {
                    Id = 3,
                    Title = "Review code changes",
                    Description = "Review pull requests from team members",
                    DueDate = DateTime.Now.AddDays(1),
                    Priority = TaskPriority.High,
                    Status = Models.TaskStatus.NotStarted,
                    CreatedAt = DateTime.Now
                }
            );
        }
    }
}
