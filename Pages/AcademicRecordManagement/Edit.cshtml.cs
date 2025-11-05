using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab4.DataAccess;

namespace Lab4.Pages.AcademicRecordManagement
{
    public class EditModel : PageModel
    {
        private readonly StudentRecordContext _context;

        public EditModel(StudentRecordContext context)
        {
            _context = context;
        }

        [BindProperty]
        public AcademicRecord AcademicRecord { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string studentId, string courseCode)
        {
            if (studentId == null || courseCode == null)
            {
                return NotFound();
            }

            var academicrecord = await _context.AcademicRecords
                .Include(a => a.Student)
                .Include(a => a.CourseCodeNavigation)
                .FirstOrDefaultAsync(m => m.StudentId == studentId && m.CourseCode == courseCode);

            if (academicrecord == null)
            {
                return NotFound();
            }

            AcademicRecord = academicrecord;
            return Page();
        }

        //
        // This OnPostAsync fixes the 'ModelState' validation issue
        //
        public async Task<IActionResult> OnPostAsync()
        {
            // FIX: Clear the ModelState errors for the navigation properties.
            // These properties are null during the POST and cause validation to fail.
            ModelState.Remove("AcademicRecord.Student");
            ModelState.Remove("AcademicRecord.CourseCodeNavigation");

            // Now, check if the *rest* of the model is valid (i.e., the Grade)
            if (!ModelState.IsValid)
            {
                // If it's still invalid, it's a real issue (like a bad Grade)
                return Page();
            }

            // 1. Find the original record in the database
            var originalRecord = await _context.AcademicRecords
                .FirstOrDefaultAsync(a =>
                    a.StudentId == AcademicRecord.StudentId &&
                    a.CourseCode == AcademicRecord.CourseCode);

            if (originalRecord == null)
            {
                return NotFound();
            }

            // 2. Apply *only* the Grade from the posted model
            originalRecord.Grade = AcademicRecord.Grade;

            try
            {
                // 3. Save the changes (EF tracker knows 'Grade' was modified)
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AcademicRecordExists(originalRecord.StudentId, originalRecord.CourseCode))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool AcademicRecordExists(string studentId, string courseCode)
        {
            return _context.AcademicRecords.Any(e => e.StudentId == studentId && e.CourseCode == courseCode);
        }
    }
}