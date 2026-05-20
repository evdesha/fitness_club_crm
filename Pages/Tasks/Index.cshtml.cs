using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessClubNewCRM.Services;
using FitnessClubNewCRM.Models;

namespace FitnessClubNewCRM.Pages.Tasks
{
    public class IndexModel : PageModel
    {
        private readonly IFitnessService _service;

        public IndexModel(IFitnessService service)
        {
            _service = service;
        }

        public List<TaskItem> Tasks { get; set; } = new();

        public async Task OnGetAsync()
        {
            // Берем задачи на следующую неделю
            var start = DateTime.Today;
            var end = DateTime.Today.AddDays(7);

            Tasks = await _service.GetTasksAsync(start, end);
        }
    }
}