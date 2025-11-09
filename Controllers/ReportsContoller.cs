using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceManagement.Data;
using StudentPerformanceManagement.Models.ViewModels;
using System.Linq;

namespace StudentPerformanceManagement.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .Include(s => s.Results)
                .ToListAsync();

            var reportData = students.Select(s => new StudentReportViewModel
            {
                StudentID = s.StudentID,
                Name = s.Name,
                Age = s.Age,
                CourseResults = s.Results.Select(r => new CourseResultViewModel
                {

                    ResultID = r.ResultID,
                    CourseName = r.CourseName,
                    Marks = r.Marks
                }).ToList(),
                TotalMarks = s.Results.Sum(r => r.Marks),
                AverageMarks = s.Results.Any() ? s.Results.Average(r => r.Marks) : 0
            }).ToList();

            return View(reportData);
        }
    }
}