using Assignment_MVC.Context;
using Assignment_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly StudentContext _studentContext;

        public HomeController(ILogger<HomeController> logger, StudentContext studentContext)
        {
            _logger = logger;
            _studentContext = studentContext;
        }
		

		public IActionResult Index()
		{
			var students = _studentContext.Students.ToList();
			ViewBag.Total = students.Count;
			return View(students);
		}

		
		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Create(Student student)
		{
			if (ModelState.IsValid)
			{
				_studentContext.Students.Add(student);
				_studentContext.SaveChanges();
				return RedirectToAction("Index");
			}
			return View(student);
		}

		[HttpPost]
		public async Task<IActionResult> Delete(int id)
		{
			var student = await _studentContext.Students.FindAsync(id);
			if (student != null)
			{
				_studentContext.Students.Remove(student);
				await _studentContext.SaveChangesAsync();
			}
			return RedirectToAction("Index");
		}

		[HttpGet]
		public async Task<IActionResult> Edit(int id)
		{
			var student = await _studentContext.Students.FindAsync(id);
			if (student == null) return NotFound();
			return View(student);
		}

		[HttpPost]
		public async Task<IActionResult> Edit(Student student)
		{
			if (ModelState.IsValid) 
			{
				var existingStudent = await _studentContext.Students.FindAsync(student.Id);
				if (existingStudent == null) return NotFound();

				existingStudent.FirstName = student.FirstName;
				existingStudent.LastName = student.LastName;
				existingStudent.RollNumber = student.RollNumber;
				existingStudent.Gender = student.Gender;

				await _studentContext.SaveChangesAsync();
				return RedirectToAction("Index");
			}

			return View(student);

		}

	}
}
