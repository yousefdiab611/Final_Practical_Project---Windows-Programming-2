using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityAssignment.Web.Models;

public class Trainee
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Image")]
    [StringLength(260)]
    public string Imag { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Address { get; set; } = string.Empty;

    [Range(0, 4)]
    public double Grade { get; set; }

    [Display(Name = "Department")]
    [ForeignKey(nameof(Department))]
    public int DeptId { get; set; }

    public Department? Department { get; set; }
    public ICollection<CrsResult> CrsResults { get; set; } = new List<CrsResult>();
}
