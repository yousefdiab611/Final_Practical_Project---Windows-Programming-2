using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityAssignment.Web.Models;

public class Instructor
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Image")]
    [StringLength(260)]
    public string Imag { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    public decimal Salary { get; set; }

    [Required]
    [StringLength(150)]
    public string Address { get; set; } = string.Empty;

    [Display(Name = "Department")]
    [ForeignKey(nameof(Department))]
    public int DeptId { get; set; }

    [Display(Name = "Course")]
    [ForeignKey(nameof(Course))]
    public int CrsId { get; set; }

    public Department? Department { get; set; }
    public Course? Course { get; set; }
}
