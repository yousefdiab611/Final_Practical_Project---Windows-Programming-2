using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityAssignment.Web.Controllers;
using UniversityAssignment.Web.Data;
using UniversityAssignment.Web.Models;

namespace UniversityAssignment.Tests;

public class InstructorControllerTests
{
    [Fact]
    public async Task Index_WithoutSearch_ReturnsAllInstructors()
    {
        await using var context = CreateContext(nameof(Index_WithoutSearch_ReturnsAllInstructors));
        SeedInstructors(context);
        var controller = new InstructorController(context);

        var result = await controller.Index(null);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Instructor>>(viewResult.Model);
        Assert.Equal(2, model.Count());
    }

    [Fact]
    public async Task Index_WithSearch_FiltersByName()
    {
        await using var context = CreateContext(nameof(Index_WithSearch_FiltersByName));
        SeedInstructors(context);
        var controller = new InstructorController(context);

        var result = await controller.Index("sara");

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Instructor>>(viewResult.Model);
        var instructor = Assert.Single(model);
        Assert.Equal("Sara Adel", instructor.Name);
    }

    [Fact]
    public async Task Details_WithUnknownId_ReturnsNotFound()
    {
        await using var context = CreateContext(nameof(Details_WithUnknownId_ReturnsNotFound));
        var controller = new InstructorController(context);

        var result = await controller.Details(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_Get_PopulatesDepartmentAndCourseLists()
    {
        await using var context = CreateContext(nameof(Create_Get_PopulatesDepartmentAndCourseLists));
        SeedLookups(context);
        var controller = new InstructorController(context);

        var result = await controller.Create();

        Assert.IsType<ViewResult>(result);
        Assert.NotNull(controller.ViewBag.Departments);
        Assert.NotNull(controller.ViewBag.Courses);
    }

    private static ApplicationDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        return new ApplicationDbContext(options);
    }

    private static void SeedInstructors(ApplicationDbContext context)
    {
        var department = new Department { Name = "SD", Manager = "Manager One" };
        var course = new Course { Name = "C#", Degree = 100, MinDegree = 60, Hrs = 30, Department = department };

        context.Departments.Add(department);
        context.Courses.Add(course);
        context.Instructors.AddRange(
            new Instructor
            {
                Name = "Sara Adel",
                Imag = "sara.jpg",
                Salary = 12000,
                Address = "Cairo",
                Department = department,
                Course = course
            },
            new Instructor
            {
                Name = "Ali Hassan",
                Imag = "ali.jpg",
                Salary = 10000,
                Address = "Alex",
                Department = department,
                Course = course
            });

        context.SaveChanges();
    }

    private static void SeedLookups(ApplicationDbContext context)
    {
        var department = new Department { Name = "OS", Manager = "Manager Two" };
        var course = new Course { Name = "Networks", Degree = 100, MinDegree = 50, Hrs = 24, Department = department };

        context.Departments.Add(department);
        context.Courses.Add(course);
        context.SaveChanges();
    }
}
