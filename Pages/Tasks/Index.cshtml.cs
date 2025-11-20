using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Pages.Tasks
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        public string SearchString { get; set; } = string.Empty;
        public string StatusFilter { get; set; } = string.Empty;
        public string PriorityFilter { get; set; } = string.Empty;

        public async Task OnGetAsync(string searchString, string statusFilter, string priorityFilter)
        {
            SearchString = searchString ?? string.Empty;
            StatusFilter = statusFilter ?? string.Empty;
            PriorityFilter = priorityFilter ?? string.Empty;

            IQueryable<TaskItem> tasksQuery = _context.Tasks;

            // Apply search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                tasksQuery = tasksQuery.Where(t => 
                    t.Title.Contains(searchString) || 
                    (t.Description != null && t.Description.Contains(searchString)));
            }

            // Apply status filter
            if (!string.IsNullOrEmpty(statusFilter) && Enum.TryParse<Models.TaskStatus>(statusFilter, out var status))
            {
                tasksQuery = tasksQuery.Where(t => t.Status == status);
            }

            // Apply priority filter
            if (!string.IsNullOrEmpty(priorityFilter) && Enum.TryParse<TaskPriority>(priorityFilter, out var priority))
            {
                tasksQuery = tasksQuery.Where(t => t.Priority == priority);
            }

            Tasks = await tasksQuery
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.DueDate)
                .ToListAsync();
        }
    }
}
