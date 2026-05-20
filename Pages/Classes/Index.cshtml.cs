using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessClubNewCRM.Services;
using FitnessClubNewCRM.Models;

namespace FitnessClubNewCRM.Pages.Classes
{
    public class IndexModel : PageModel
    {
        private readonly IFitnessService _service;

        public IndexModel(IFitnessService service)
        {
            _service = service;
        }

        public List<GroupClass> Classes { get; set; } = new();

        public async Task OnGetAsync()
        {
            // Получаем все занятия, начиная с сегодняшнего дня, на 7 дней вперед
            Classes = await _service.GetAllClassesWeekAsync(DateTime.Today);
        }
    }
}