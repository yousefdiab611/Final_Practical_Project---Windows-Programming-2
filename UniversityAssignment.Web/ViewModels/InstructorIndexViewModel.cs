using UniversityAssignment.Web.Models;

namespace UniversityAssignment.Web.ViewModels;

public class InstructorIndexViewModel
{
    public string? SearchText { get; set; }
    public IEnumerable<Instructor> Instructors { get; set; } = Enumerable.Empty<Instructor>();
}
