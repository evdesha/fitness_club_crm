using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessClubNewCRM.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        public int MemberId { get; set; }
        [ForeignKey("MemberId")]
        public Member Member { get; set; } = null!;

        public int ClassId { get; set; }
        [ForeignKey("ClassId")]
        public GroupClass GroupClass { get; set; } = null!;

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string Status { get; set; } = "Записан";

        // Отметка о посещении
        public bool? Attended { get; set; } // null - не отмечено, true - был, false - не был
    }
}