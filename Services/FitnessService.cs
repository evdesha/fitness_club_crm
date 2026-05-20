using Microsoft.EntityFrameworkCore;
using FitnessClubNewCRM.Data;
using FitnessClubNewCRM.Models;

namespace FitnessClubNewCRM.Services
{
    public class FitnessService : IFitnessService
    {
        private readonly FitnessClubContext _context;

        public FitnessService(FitnessClubContext context)
        {
            _context = context;
        }

        public async Task<List<GroupClass>> GetScheduleAsync(DateTime date)
        {
            return await _context.GroupClasses
                .AsNoTracking() // Оптимизация из Лекции 11
                .Include(c => c.Trainer)
                .Where(c => c.StartDateTime.Date == date.Date)
                .OrderBy(c => c.StartDateTime)
                .ToListAsync();
        }

        public async Task<List<Trainer>> GetAllTrainersAsync()
        {
            return await _context.Trainers.AsNoTracking().ToListAsync();
        }

        public async Task<List<Member>> GetAllMembersAsync()
        {
            return await _context.Members.AsNoTracking().ToListAsync();
        }

        public async Task<List<Payment>> GetPaymentsAsync(DateTime start, DateTime end)
        {
            return await _context.Payments
                .AsNoTracking()
                .Include(p => p.Member)
                .Where(p => p.PaymentDate >= start && p.PaymentDate <= end)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<List<TaskItem>> GetTasksAsync(DateTime start, DateTime end)
        {
            return await _context.Tasks
                .AsNoTracking()
                .Where(t => t.DueDate >= start && t.DueDate <= end)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<List<GroupClass>> GetAllClassesWeekAsync(DateTime start)
        {
            var end = start.AddDays(7);
            return await _context.GroupClasses
                .AsNoTracking()
                .Include(c => c.Trainer)
                .Where(c => c.StartDateTime >= start && c.StartDateTime < end)
                .OrderBy(c => c.StartDateTime)
                .ToListAsync();
        }
    }
}