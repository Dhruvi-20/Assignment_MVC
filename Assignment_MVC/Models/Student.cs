using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using static Assignment_MVC.Enums.Enums;

namespace Assignment_MVC.Models
{
	public class Student
	{
		public int Id { get; set; }
		[Required]
		public string FirstName { get; set; }
		[Required]
		public string LastName { get; set; }
		[Required]
		public int RollNumber { get; set; }
		public Gender Gender { get; set; }
		public DateTime CreatedDate { get; set; } = DateTime.Now;
	}
}
