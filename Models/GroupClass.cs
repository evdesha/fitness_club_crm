using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessClubNewCRM.Models
{
    public class GroupClass
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(50)]
        public string ClassName { get; set; } = "";
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        [StringLength(30)]
        public string Room { get; set; } = "";

        public int TrainerId { get; set; }
        [ForeignKey("TrainerId")]
        public Trainer Trainer { get; set; } = null!;

        public int MaxCapacity { get; set; }
    }
}