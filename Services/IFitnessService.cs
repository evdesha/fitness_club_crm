using FitnessClubNewCRM.Models;

namespace FitnessClubNewCRM.Services
{
    public interface IFitnessService
    {
        Task<List<GroupClass>> GetScheduleAsync(DateTime date);
        Task<List<Trainer>> GetAllTrainersAsync();
        Task<List<Member>> GetAllMembersAsync();
        Task<List<Payment>> GetPaymentsAsync(DateTime start, DateTime end);
        Task<List<TaskItem>> GetTasksAsync(DateTime start, DateTime end);
        Task<List<GroupClass>> GetAllClassesWeekAsync(DateTime start);
    }
}