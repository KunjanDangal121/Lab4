using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab4.DataAccess; // Make sure this namespace is correct

namespace Lab4.Pages.StudentManagement
{
    public class IndexModel : PageModel
    {
        private readonly StudentRecordContext _context;

        public IndexModel(StudentRecordContext context)
        {
            _context = context;
        }

        // Properties for sorting
        public string NameSort { get; set; } = "name_asc";
        public string CourseCountSort { get; set; } = "count_asc";
        public string GradeAvgSort { get; set; } = "avg_asc";

        // Custom structure to hold the combined Student + Aggregated data
        public IList<StudentSummary> StudentSummaryList { get; set; } = default!;

        public async Task OnGetAsync(string sortOrder)
        {
            // Set current sort states for the view
            NameSort = sortOrder == "name_desc" ? "name_asc" : "name_desc";
            CourseCountSort = sortOrder == "count_desc" ? "count_asc" : "count_desc";
            GradeAvgSort = sortOrder == "avg_desc" ? "avg_asc" : "avg_desc";

            // 1. Fetch data and perform aggregation using LINQ
            var studentData = await _context.Students
                .Select(s => new StudentSummary
                {
                    Student = s,
                    NumberCourses = s.AcademicRecords.Count(), // Calculate Number of Courses
                    AverageGrade = s.AcademicRecords.Any()
                        ? s.AcademicRecords.Average(a => (double?)a.Grade) // Calculate Average Grade
                        : null
                })
                .ToListAsync();

            // 2. Apply sorting based on the 'sortOrder' parameter
            IOrderedEnumerable<StudentSummary> sortedStudents;

            switch (sortOrder)
            {
                case "name_desc":
                    sortedStudents = studentData.OrderByDescending(s => s.Student.Name);
                    break;
                case "name_asc":
                    sortedStudents = studentData.OrderBy(s => s.Student.Name);
                    break;
                case "count_desc":
                    sortedStudents = studentData.OrderByDescending(s => s.NumberCourses);
                    break;
                case "count_asc":
                    sortedStudents = studentData.OrderBy(s => s.NumberCourses);
                    break;
                case "avg_desc":
                    sortedStudents = studentData.OrderByDescending(s => s.AverageGrade ?? 0);
                    break;
                case "avg_asc":
                    sortedStudents = studentData.OrderBy(s => s.AverageGrade ?? 0);
                    break;
                default:
                    sortedStudents = studentData.OrderBy(s => s.Student.Name);
                    break;
            }

            StudentSummaryList = sortedStudents.ToList();
        }

        // Handler to perform deletion directly from the Index page
        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);

            if (student != null)
            {
                // 1. IMPORTANT: Delete all associated Academic Records first
                var academicRecords = await _context.AcademicRecords
                    .Where(a => a.StudentId == id)
                    .ToListAsync();

                _context.AcademicRecords.RemoveRange(academicRecords);

                // 2. Delete the Student
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }

    // Helper class to combine Student properties with calculated summary data
    public class StudentSummary
    {
        public Student Student { get; set; } = default!;
        public int NumberCourses { get; set; }
        public double? AverageGrade { get; set; } // Use double? to handle null (no courses)
    }
}