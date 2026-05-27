using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniversityAssignment.Web.Data;
using UniversityAssignment.Web.Models;

namespace UniversityAssignment.Web.Controllers;

public class TraineeController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var trainees = await context.Trainees
            .Include(trainee => trainee.Department)
            .AsNoTracking()
            .OrderBy(trainee => trainee.Name)
            .ToListAsync();

        return View(trainees);
    }

    public async Task<IActionResult> Create()
    {
        await LoadDepartmentsAsync();
        return View(new Trainee());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Trainee trainee)
    {
        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync(trainee.DeptId);
            return View(trainee);
        }

        context.Trainees.Add(trainee);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var trainee = await context.Trainees.FindAsync(id);
        if (trainee is null)
        {
            return NotFound();
        }

        await LoadDepartmentsAsync(trainee.DeptId);
        return View(trainee);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Trainee trainee)
    {
        if (id != trainee.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync(trainee.DeptId);
            return View(trainee);
        }

        context.Update(trainee);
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
