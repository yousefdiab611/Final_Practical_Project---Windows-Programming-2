using UniversityAssignment.Web.Models;

namespace UniversityAssignment.Web.Data;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        if (context.Departments.Any())
        {
            return;
        }

        var softwareDepartment = new Department { Name = "Software Development", Manager = "Dr. Mona Adel" };
        var networkDepartment = new Department { Name = "Network Engineering", Manager = "Dr. Karim Samir" };

        var csharpCourse = new Course
        {
            Name = "Advanced C#",
            Degree = 100,
            MinDegree = 60,
            Hrs = 36,
            Department = softwareDepartment
        };
        var mvcCourse = new Course
        {
            Name = "ASP.NET MVC",
            Degree = 100,
            MinDegree = 65,
            Hrs = 42,
            Department = softwareDepartment
        };
        var networksCourse = new Course
        {
            Name = "Computer Networks",
            Degree = 100,
            MinDegree = 55,
            Hrs = 30,
            Department = networkDepartment
        };

        var instructors = new[]
        {
            new Instructor
            {
                Name = "Sara Adel",
                Imag = "sara-adel.jpg",
                Salary = 15000,
                Address = "Cairo",
                Department = softwareDepartment,
                Course = mvcCourse
            },
            new Instructor
            {
                Name = "Ali Hassan",
                Imag = "ali-hassan.jpg",
                Salary = 13000,
                Address = "Alexandria",
                Department = softwareDepartment,
                Course = csharpCourse
            },
            new Instructor
            {
                Name = "Nour Tarek",
                Imag = "nour-tarek.jpg",
                Salary = 12500,
                Address = "Giza",
                Department = networkDepartment,
                Course = networksCourse
            }
        };

        var trainees = new[]
        {
            new Trainee
            {
                Name = "Omar Emad",
                Imag = "omar-emad.jpg",
                Address = "Cairo",
                Grade = 3.2,
                Department = softwareDepartment
            },
            new Trainee
            {
                Name = "Laila Mostafa",
                Imag = "laila-mostafa.jpg",
                Address = "Mansoura",
                Grade = 3.8,
                Department = networkDepartment
            }
        };

        context.Departments.AddRange(softwareDepartment, networkDepartment);
        context.Courses.AddRange(csharpCourse, mvcCourse, networksCourse);
        context.Instructors.AddRange(instructors);
        context.Trainees.AddRange(trainees);
        context.CrsResults.AddRange(
            new CrsResult { Degree = 88, Course = mvcCourse, Trainee = trainees[0] },
            new CrsResult { Degree = 91, Course = networksCourse, Trainee = trainees[1] });

        context.SaveChanges();
    }
}
