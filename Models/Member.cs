using System.ComponentModel.DataAnnotations;

namespace FitnessClubNewCRM.Models
{
	public class Member
	{
		[Key]
		public int Id { get; set; }
		[Required, StringLength(100)]
		public string FullName { get; set; } = "";
		[Phone]
		public string Phone { get; set; } = "";
        [EmailAddress]
        public string? Email { get; set; }
		public DateTime RegistrationDate { get; set; } = DateTime.Now;
        // Статусы: Новый, Активный, Заморожен, В архиве
        [StringLength(20)]
		public string Status { get; set; } = "Новый";
	}
}