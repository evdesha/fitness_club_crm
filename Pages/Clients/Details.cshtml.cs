using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessClubNewCRM.Data;
using FitnessClubNewCRM.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClubNewCRM.Pages.Clients
{
    public class DetailsModel : PageModel
    {
        private readonly FitnessClubContext _context;

        public DetailsModel(FitnessClubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Member? Member { get; set; }
        public List<Enrollment> Enrollments { get; set; } = new();
        public List<Payment> Payments { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Member = await _context.Members.FindAsync(id);
            if (Member == null)
                return NotFound();

            Enrollments = await _context.Enrollments
                .Include(e => e.GroupClass)
                .ThenInclude(gc => gc.Trainer)
                .Where(e => e.MemberId == id)
                .ToListAsync();

            Payments = await _context.Payments
                .Where(p => p.MemberId == id)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (Member == null)
                return NotFound();

            _context.Members.Update(Member);
            await _context.SaveChangesAsync();
            return RedirectToPage(new { id = Member.Id });
        }
    }
}