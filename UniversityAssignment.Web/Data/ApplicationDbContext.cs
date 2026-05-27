using Microsoft.EntityFrameworkCore;
using UniversityAssignment.Web.Models;

namespace UniversityAssignment.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<Trainee> Trainees => Set<Trainee>();
    public DbSet<CrsResult> CrsResults => Set<CrsResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Course>()
            .HasOne(course => course.Department)
            .WithMany(department => department.Courses)
            .HasForeignKey(course => course.DeptId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Instructor>()
            .HasOne(instructor => instructor.Department)
            .WithMany(department => department.Instructors)
            .HasForeignKey(instructor => instructor.DeptId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Instructor>()
            .HasOne(instructor => instructor.Course)
            .WithMany(course => course.Instructors)
            .HasForeignKey(instructor => instructor.CrsId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Trainee>()
            .HasOne(trainee => trainee.Department)
            .WithMany(department => department.Trainees)
            .HasForeignKey(trainee => trainee.DeptId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CrsResult>()
            .HasOne(result => result.Course)
            .WithMany(course => course.CrsResults)
            .HasForeignKey(result => result.CrsId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CrsResult>()
            .HasOne(result => result.Trainee)
            .WithMany(trainee => trainee.CrsResults)
            .HasForeignKey(result => result.TraineeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
