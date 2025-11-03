using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab4.DataAccess;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lab4.Pages.StudentManagement
{
    public class DetailsModel : PageModel
    {
        private readonly StudentRecordContext _context;

        public DetailsModel(StudentRecordContext context)
        {
            _context = context;
        }

        public Student Student { get; set; } = default!;

        // Sorting properties for the Academic Records table
        public string CourseSort { get; set; } = "course_desc";
        public string GradeSort { get; set; } = "grade_asc";

        public async Task<IActionResult> OnGetAsync(string id, string sortOrder)
        {
            if (id == null || _context.Students == null)
            {
                return NotFound();
            }

            // Set current sort states for the view
            CourseSort = sortOrder == "course_desc" ? "course_asc" : "course_desc";
            GradeSort = sortOrder == "grade_desc" ? "grade_asc" : "grade_desc";

            // 1. Load the Student with Academic Records and Course Titles using Include/ThenInclude
            var student = await _context.Students
                .Include(s => s.AcademicRecords)
                .ThenInclude(ar => ar.CourseCodeNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            // 2. Apply sorting to the Academic Records collection (New/Missing Logic)
            IEnumerable<AcademicRecord> sortedRecords = student.AcademicRecords;

            switch (sortOrder)
            {
                case "course_desc":
                    sortedRecords = student.AcademicRecords.OrderByDescending(ar => ar.CourseCodeNavigation.Title);
                    break;
                case "course_asc":
                    sortedRecords = student.AcademicRecords.OrderBy(ar => ar.CourseCodeNavigation.Title);
                    break;
                case "grade_desc":
                    sortedRecords = student.AcademicRecords.OrderByDescending(ar => ar.Grade);
                    break;
                case "grade_asc":
                    sortedRecords = student.AcademicRecords.OrderBy(ar => ar.Grade);
                    break;
                default:
                    // Default sort if no sortOrder is provided (e.g., sort by Course Title asc)
                    sortedRecords = student.AcademicRecords.OrderBy(ar => ar.CourseCodeNavigation.Title);
                    break;
            }

            // 3. Replace the original collection with the sorted one
            student.AcademicRecords = sortedRecords.ToList();

            // 4. Assign the student object and return the page (Missing Logic)
            Student = student;
            return Page();
        }
    }
}