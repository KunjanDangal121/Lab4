using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Lab4.DataAccess;

public partial class StudentRecordContext : DbContext
{
    public StudentRecordContext()
    {
    }

    public StudentRecordContext(DbContextOptions<StudentRecordContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AcademicRecord> AcademicRecords { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    // REMOVED THE OnConfiguring METHOD COMPLETELY

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Keep all the existing modelBuilder code as is
        modelBuilder.Entity<AcademicRecord>(entity =>
        {
            entity.HasKey(e => new { e.StudentId, e.CourseCode }).HasName("PK__Academic__3D052599D03BE815");
            // ... rest of your existing code remains the same
        });

        // ... rest of your existing modelBuilder code
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}