using Lab4.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lab4.Pages.StudentManagement
{
    public class CreateModel : PageModel
    {
        private readonly Lab4.DataAccess.StudentRecordContext _context;

        public CreateModel(Lab4.DataAccess.StudentRecordContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Student Student { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            // 1. Initial check (from scaffolded code)
            if (!ModelState.IsValid || _context.Students == null || Student == null)
            {
                return Page();
            }

            // 2. NEW REQUIREMENT: Check for Duplicate Student ID before saving
            bool studentIdExists = await _context.Students.AnyAsync(s => s.Id == Student.Id);

            if (studentIdExists)
            {
                // Add a model error to the "Id" field, which will be displayed by asp-validation-for="Student.Id"
                ModelState.AddModelError("Student.Id", $"Student id, {Student.Id} already exists");
                return Page(); // Return to the page to display the error
            }

            // 3. Save the new Student (original scaffolded code)
            _context.Students.Add(Student);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
