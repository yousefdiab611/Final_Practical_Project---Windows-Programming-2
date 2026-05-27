using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityAssignment.Web.Data;
using UniversityAssignment.Web.Models;

namespace UniversityAssignment.Web.Controllers;

public class DepartmentController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var departments = await context.Departments
            .AsNoTracking()
            .OrderBy(department => department.Name)
            .ToListAsync();

        return View(departments);
    }

    public IActionResult Create()
    {
        return View(new Department());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department department)
    {
        if (!ModelState.IsValid)
        {
            return View(department);
        }

        context.Departments.Add(department);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var department = await context.Departments.FindAsync(id);
        return department is null ? NotFound() : View(department);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Department department)
    {
        if (id != department.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(department);
        }

        context.Update(department);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
