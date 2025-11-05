using Lab4.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lab4.Pages.AcademicRecordManagement
{
    public class IndexModel : PageModel
    {
        private readonly StudentRecordContext _context;

        public IndexModel(StudentRecordContext context)
        {
            _context = context;
        }

        // Sorting properties
        public string CourseSort { get; set; } = "course_asc";
        public string StudentSort { get; set; } = "student_asc";
        public string GradeSort { get; set; } = "grade_asc";

        public IList<AcademicRecord> AcademicRecord { get; set; } = default!;

        public async Task OnGetAsync(string sortOrder)
        {
            // Set current sort states for the view
            CourseSort = sortOrder == "course_desc" ? "course_asc" : "course_desc";
            StudentSort = sortOrder == "student_desc" ? "student_asc" : "student_desc";
            GradeSort = sortOrder == "grade_desc" ? "grade_asc" : "grade_desc";

            var records = _context.AcademicRecords
                // Eager loading to get Course Title and Student Name
                .Include(a => a.CourseCodeNavigation)
                .Include(a => a.Student)
                .AsQueryable();

            // Apply sorting based on the 'sortOrder' parameter
            switch (sortOrder)
            {
                case "course_desc":
                    // Sort by Course Title alphabetically in descending order
                    records = records.OrderByDescending(s => s.CourseCodeNavigation.Title);
                    break;
                case "student_desc":
                    // Sort by Student Name alphabetically in descending order
                    records = records.OrderByDescending(s => s.Student.Name);
                    break;
                case "grade_desc":
                    // Sort by Grade numerically in descending order
                    records = records.OrderByDescending(s => s.Grade);
                    break;
                case "course_asc":
                    records = records.OrderBy(s => s.CourseCodeNavigation.Title);
                    break;
                case "student_asc":
                    records = records.OrderBy(s => s.Student.Name);
                    break;
                case "grade_asc":
                    records = records.OrderBy(s => s.Grade);
                    break;
                default:
                    // Default sort
                    records = records.OrderBy(s => s.CourseCodeNavigation.Title);
                    break;
            }

            AcademicRecord = await records.ToListAsync();
        }



        // We will add the OnPostDeleteAsync method here in the next step
        public async Task<IActionResult> OnPostDeleteAsync(string studentId, string courseCode)
        {
            if (studentId == null || courseCode == null)
            {
                return NotFound();
            }

            var academicRecord = await _context.AcademicRecords
                .FirstOrDefaultAsync(m => m.StudentId == studentId && m.CourseCode == courseCode);

            if (academicRecord != null)
            {
                _context.AcademicRecords.Remove(academicRecord);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}