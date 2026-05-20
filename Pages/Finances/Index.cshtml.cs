using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessClubNewCRM.Services;
using FitnessClubNewCRM.Models;

namespace FitnessClubNewCRM.Pages.Finances
{
    public class IndexModel : PageModel
    {
        private readonly IFitnessService _service;

        public IndexModel(IFitnessService service)
        {
            _service = service;
        }

        public List<Payment> Payments { get; set; } = new();
        public decimal TotalAmount { get; set; }

        public async Task OnGetAsync()
        {
            // Берем период с прошлого месяца по сегодня
            var start = DateTime.Today.AddDays(-30);
            var end = DateTime.Today;

            Payments = await _service.GetPaymentsAsync(start, end);
            TotalAmount = Payments.Sum(p => p.Amount);
        }
    }
}