using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityAssignment.Web.Models;

public class CrsResult
{
    public int Id { get; set; }

    [Range(0, 1000)]
    public int Degree { get; set; }

    [Display(Name = "Course")]
    [ForeignKey(nameof(Course))]
    public int CrsId { get; set; }

    [Display(Name = "Trainee")]
    [ForeignKey(nameof(Trainee))]
    public int TraineeId { get; set; }

    public Course? Course { get; set; }
    public Trainee? Trainee { get; set; }
}
