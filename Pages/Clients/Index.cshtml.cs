using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessClubNewCRM.Data;
using FitnessClubNewCRM.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FitnessClubNewCRM.Pages.Clients
{
    public class IndexModel : PageModel
    {
        private readonly FitnessClubContext _context;

        public IndexModel(FitnessClubContext context)
        {
            _context = context;
        }

        public List<Member> Members { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchName { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchPhone { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? StatusFilter { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Members.AsQueryable();

            if (!string.IsNullOrEmpty(SearchName))
                query = query.Where(m => m.FullName.Contains(SearchName));

            if (!string.IsNullOrEmpty(SearchPhone))
                query = query.Where(m => m.Phone.Contains(SearchPhone));

            if (!string.IsNullOrEmpty(StatusFilter))
                query = query.Where(m => m.Status == StatusFilter);

            Members = await query.ToListAsync();
        }

        public async Task<IActionResult> OnPostAddClientAsync(string FullName, string Phone, string? Email, string Status)
        {
            var newMember = new Member
            {
                FullName = FullName,
                Phone = Phone,
                Email = Email,
                Status = Status,
                RegistrationDate = DateTime.Now
            };

            _context.Members.Add(newMember);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostChangeStatusAsync(int memberId, string newStatus)
        {
            var member = await _context.Members.FindAsync(memberId);
            if (member != null)
            {
                member.Status = newStatus;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}