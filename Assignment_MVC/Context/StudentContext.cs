using Assignment_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_MVC.Context
{
	public class StudentContext : DbContext
	{
		public StudentContext(DbContextOptions<StudentContext> options) : base(options)
		{
		}
		public DbSet<Student> Students { get; set; }
	}
}
