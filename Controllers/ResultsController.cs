using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceManagement.Data;
using StudentPerformanceManagement.Models;

namespace StudentPerformanceManagement.Controllers
{
    [Authorize]
    public class ResultsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResultsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Results/Create
        public IActionResult Create(int? studentId)
        {
            var students = _context.Students
                .Select(s => new SelectListItem
                {
                    Value = s.StudentID.ToString(),
                    Text = $"#{s.StudentID} - {s.Name}",
                    Selected = studentId.HasValue && s.StudentID == studentId.Value
                })
                .ToList();

            ViewData["StudentID"] = students;
            if (studentId.HasValue)
            {
                ViewData["PreselectedStudentId"] = studentId.Value;
            }
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StudentID,CourseName,Marks")] Result result)
        {
            
            var existingResult = await _context.Results
                .FirstOrDefaultAsync(r => r.StudentID == result.StudentID &&
                                         r.CourseName.ToLower() == result.CourseName.ToLower());

            if (existingResult != null)
            {
                ModelState.AddModelError("CourseName",
                    "This student already has a result for this course. Please edit the existing result instead.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(result);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Result added successfully!";
                return RedirectToAction("Index", "Reports");
            }

           
            var students = _context.Students
                .Select(s => new SelectListItem
                {
                    Value = s.StudentID.ToString(),
                    Text = $"#{s.StudentID} - {s.Name}"
                })
                .ToList();

            ViewData["StudentID"] = students;
            return View(result);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var result = await _context.Results.FindAsync(id);
            if (result == null) return NotFound();

            // Create dropdown with ID and Name
            var students = _context.Students
                .Select(s => new SelectListItem
                {
                    Value = s.StudentID.ToString(),
                    Text = $"#{s.StudentID} - {s.Name}"
                })
                .ToList();

            ViewData["StudentID"] = students;
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ResultID,StudentID,CourseName,Marks")] Result result)
        {
            if (id != result.ResultID) return NotFound();

            // Check for duplicate course for the same student (excluding current result)
            var existingResult = await _context.Results
                .FirstOrDefaultAsync(r => r.StudentID == result.StudentID &&
                                         r.CourseName.ToLower() == result.CourseName.ToLower() &&
                                         r.ResultID != result.ResultID);

            if (existingResult != null)
            {
                ModelState.AddModelError("CourseName",
                    "This student already has a result for this course.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(result);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Result updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ResultExists(result.ResultID))
                        return NotFound();
                    throw;
                }
                return RedirectToAction("Index", "Reports");
            }

           
            var students = _context.Students
                .Select(s => new SelectListItem
                {
                    Value = s.StudentID.ToString(),
                    Text = $"#{s.StudentID} - {s.Name}"
                })
                .ToList();

            ViewData["StudentID"] = students;
            return View(result);
        }

       
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var result = await _context.Results
                .Include(r => r.Student)
                .FirstOrDefaultAsync(m => m.ResultID == id);

            if (result == null) return NotFound();

            return View(result);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _context.Results.FindAsync(id);
            if (result != null)
            {
                _context.Results.Remove(result);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Result deleted successfully!";
            }
            return RedirectToAction("Index", "Reports");
        }

        private bool ResultExists(int id)
        {
            return _context.Results.Any(e => e.ResultID == id);
        }
    }
}