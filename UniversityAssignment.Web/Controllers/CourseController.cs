using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniversityAssignment.Web.Data;
using UniversityAssignment.Web.Models;

namespace UniversityAssignment.Web.Controllers;

public class CourseController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var courses = await context.Courses
            .Include(course => course.Department)
            .AsNoTracking()
            .OrderBy(course => course.Name)
            .ToListAsync();

        return View(courses);
    }

    public async Task<IActionResult> Create()
    {
        await LoadDepartmentsAsync();
        return View(new Course());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync(course.DeptId);
            return View(course);
        }

        context.Courses.Add(course);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var course = await context.Courses.FindAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        await LoadDepartmentsAsync(course.DeptId);
        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course course)
    {
        if (id != course.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync(course.DeptId);
            return View(course);
        }

        context.Update(course);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDepartmentsAsync(int? selectedValue = null)
    {
        var departments = await context.Departments
            .AsNoTracking()
            .OrderBy(department => department.Name)
            .ToListAsync();

        ViewBag.Departments = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), selectedValue);
    }
}
