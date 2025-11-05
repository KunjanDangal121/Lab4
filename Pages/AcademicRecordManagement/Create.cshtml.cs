using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Lab4.DataAccess;
using System.Linq;
using System.Threading.Tasks; // Added this using statement

namespace Lab4.Pages.AcademicRecordManagement
{
    public class CreateModel : PageModel
    {
        private readonly StudentRecordContext _context;

        public CreateModel(StudentRecordContext context)
        {
            _context = context;
        }

        // This OnGet handler prepares the dropdown lists
        public async Task<IActionResult> OnGetAsync()
        {
            await PopulateDropdownListsAsync();
            return Page();
        }

        [BindProperty]
        public AcademicRecord AcademicRecord { get; set; } = default!;

        public SelectList CoursesSelectList { get; set; }
        public SelectList StudentsSelectList { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            // Clear ModelState errors for navigation properties
            ModelState.Remove("AcademicRecord.Student");
            ModelState.Remove("AcademicRecord.CourseCodeNavigation");

            // Duplicate Validation
            bool recordExists = await _context.AcademicRecords.AnyAsync(
                ar => ar.StudentId == AcademicRecord.StudentId &&
                      ar.CourseCode == AcademicRecord.CourseCode);

            if (recordExists)
            {
                ModelState.AddModelError(string.Empty, "The specified academic record already exists!");
            }

            if (!ModelState.IsValid || AcademicRecord == null)
            {
                // If the model is invalid, we must repopulate the dropdowns
                await PopulateDropdownListsAsync();
                return Page();
            }

            _context.AcademicRecords.Add(AcademicRecord);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        // Helper method for Improved Dropdowns
        private async Task PopulateDropdownListsAsync()
        {
            // Create a list for the Courses dropdown
            var courses = await _context.Courses
                .Select(c => new
                {
                    c.Code,
                    DisplayText = $"{c.Code} - {c.Title}"
                })
                .ToListAsync();

            // Create a list for the Students dropdown
            var students = await _context.Students
                .Select(s => new
                {
                    s.Id,
                    DisplayText = $"{s.Id} - {s.Name}"
                })
                .ToListAsync();

            CoursesSelectList = new SelectList(courses, "Code", "DisplayText");
            StudentsSelectList = new SelectList(students, "Id", "DisplayText");
        }
    }
}