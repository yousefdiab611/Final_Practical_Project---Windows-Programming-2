using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniversityAssignment.Web.Data;
using UniversityAssignment.Web.Models;

namespace UniversityAssignment.Web.Controllers;

public class InstructorController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? searchText)
    {
        var query = context.Instructors
            .Include(instructor => instructor.Department)
            .Include(instructor => instructor.Course)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var normalizedSearch = searchText.Trim().ToLower();
            query = query.Where(instructor => instructor.Name.ToLower().Contains(normalizedSearch));
        }

        ViewBag.SearchText = searchText;
        var instructors = await query.OrderBy(instructor => instructor.Name).ToListAsync();
        return View(instructors);
    }

    public async Task<IActionResult> Details(int id)
    {
        var instructor = await context.Instructors
            .Include(item => item.Department)
            .Include(item => item.Course)
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        return instructor is null ? NotFound() : View(instructor);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelectionsAsync();
        return View(new Instructor());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Instructor instructor)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectionsAsync(instructor.DeptId, instructor.CrsId);
            return View(instructor);
        }

        context.Instructors.Add(instructor);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var instructor = await context.Instructors.FindAsync(id);
        if (instructor is null)
        {
            return NotFound();
        }

        await LoadSelectionsAsync(instructor.DeptId, instructor.CrsId);
        return View(instructor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Instructor instructor)
    {
        if (id != instructor.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await LoadSelectionsAsync(instructor.DeptId, instructor.CrsId);
            return View(instructor);
        }

        context.Update(instructor);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelectionsAsync(int? departmentId = null, int? courseId = null)
    {
        var departments = await context.Departments
            .AsNoTracking()
            .OrderBy(department => department.Name)
            .ToListAsync();
        var courses = await context.Courses
            .AsNoTracking()
            .OrderBy(course => course.Name)
            .ToListAsync();

        ViewBag.Departments = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), departmentId);
        ViewBag.Courses = new SelectList(courses, nameof(Course.Id), nameof(Course.Name), courseId);
    }
}
