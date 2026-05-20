using System.ComponentModel.DataAnnotations;

namespace FitnessClubNewCRM.Models
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }  

        public DateTime DueDate { get; set; }

        [StringLength(20)]
        public string Priority { get; set; } = "Средний";

        [StringLength(20)]
        public string Status { get; set; } = "В работе";
    }
}