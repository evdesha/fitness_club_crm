using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessClubNewCRM.Data;
using FitnessClubNewCRM.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClubNewCRM.Pages.Schedule
{
    public class DetailsModel : PageModel
    {
        private readonly FitnessClubContext _context;

        public DetailsModel(FitnessClubContext context)
        {
            _context = context;
        }

        public GroupClass? Class { get; set; }
        public List<Enrollment> Enrollments { get; set; } = new();
        public int EnrolledCount { get; set; }

        public async Task<IActionResult> OnGetAsync(int classId)
        {
            Class = await _context.GroupClasses
                .Include(c => c.Trainer)
                .FirstOrDefaultAsync(c => c.Id == classId);

            if (Class == null)
                return NotFound();

            Enrollments = await _context.Enrollments
                .Include(e => e.Member)
                .Where(e => e.ClassId == classId)
                .ToListAsync();

            EnrolledCount = Enrollments.Count;

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAttendanceAsync(int enrollmentId, bool? attended)
        {
            var enrollment = await _context.Enrollments.FindAsync(enrollmentId);
            if (enrollment != null)
            {
                enrollment.Attended = attended;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { classId = enrollment.ClassId });
        }
    }
}