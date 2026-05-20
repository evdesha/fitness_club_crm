using System.ComponentModel.DataAnnotations;

namespace FitnessClubNewCRM.Models
{
	public class Trainer
	{
		[Key]
		public int Id { get; set; }

		[Required, StringLength(100)]
		public string FullName { get; set; } = "";

		[StringLength(50)]
		public string Specialization { get; set; } = "";

		[Phone]  
		public string Phone { get; set; } = "";
	}
}