using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessClubNewCRM.Data;
using FitnessClubNewCRM.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClubNewCRM.Pages.Trainers
{
    public class IndexModel : PageModel
    {
        private readonly FitnessClubContext _context;

        public IndexModel(FitnessClubContext context)
        {
            _context = context;
        }

        public List<Trainer> Trainers { get; set; } = new();
        public Dictionary<int, List<GroupClass>> Classes { get; set; } = new();

        public async Task OnGetAsync()
        {
            Trainers = await _context.Trainers.ToListAsync();

            var allClasses = await _context.GroupClasses
                .Include(c => c.Trainer)
                .ToListAsync();

            Classes = allClasses
                .GroupBy(c => c.TrainerId)
                .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}