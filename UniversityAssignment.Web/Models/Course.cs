using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityAssignment.Web.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 1000)]
    public int Degree { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Minimum Degree")]
    public int MinDegree { get; set; }

    [Range(1, 200)]
    [Display(Name = "Hours")]
    public int Hrs { get; set; }

    [Display(Name = "Department")]
    [ForeignKey(nameof(Department))]
    public int DeptId { get; set; }

    public Department? Department { get; set; }

    public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
    public ICollection<CrsResult> CrsResults { get; set; } = new List<CrsResult>();
}
