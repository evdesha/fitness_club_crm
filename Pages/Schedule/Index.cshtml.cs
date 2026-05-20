using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessClubNewCRM.Data;
using FitnessClubNewCRM.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClubNewCRM.Pages.Schedule
{
    public class IndexModel : PageModel
    {
        private readonly FitnessClubContext _context;

        public IndexModel(FitnessClubContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public DateTime SelectedDate { get; set; } = DateTime.Today;

        public List<GroupClass> Classes { get; set; } = new();

        public GroupClass? SelectedClass { get; set; }
        public List<Enrollment>? Enrollments { get; set; }
        public int EnrolledCount { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SelectedClassId { get; set; }

        public async Task OnGetAsync(string? direction, int? SelectedClassId)
        {
            // ќбработка навигации по датам
            if (direction == "prev")
                SelectedDate = SelectedDate.AddDays(-1);
            else if (direction == "next")
                SelectedDate = SelectedDate.AddDays(1);

            // «агружаем зан€ти€ на выбранную дату
            Classes = await _context.GroupClasses
                .Include(c => c.Trainer)
                .Where(c => c.StartDateTime.Date == SelectedDate.Date)
                .OrderBy(c => c.StartDateTime)
                .ToListAsync();

            // ≈сли передан ID выбранного зан€ти€, загружаем его детали и участников
            if (SelectedClassId.HasValue)
            {
                this.SelectedClass = await _context.GroupClasses
                    .Include(c => c.Trainer)
                    .FirstOrDefaultAsync(c => c.Id == SelectedClassId.Value);

                if (this.SelectedClass != null)
                {
                    Enrollments = await _context.Enrollments
                        .Include(e => e.Member)
                        .Where(e => e.ClassId == this.SelectedClass.Id)
                        .ToListAsync();

                    EnrolledCount = Enrollments.Count;
                }
            }
        }

        public async Task<IActionResult> OnPostUpdateAttendanceAsync(int enrollmentId, bool? attended)
        {
            var enrollment = await _context.Enrollments.FindAsync(enrollmentId);
            if (enrollment != null)
            {
                enrollment.Attended = attended;
                await _context.SaveChangesAsync();
            }

            // ¬озвращаемс€ на страницу с выбранным зан€тием
            return RedirectToPage(new
            {
                SelectedDate = SelectedDate.ToString("yyyy-MM-dd"),
                SelectedClassId = enrollment.ClassId
            });
        }
    }
}