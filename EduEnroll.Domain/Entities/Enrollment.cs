namespace EduEnroll.Domain.Entities;


public class Enrollment
{

    public int Id { get; set; }

    public int StudentId { get; set; }


    public int CourseId { get; set; }


    public DateTime DateEnrolled { get; set; }

    public byte[]? RowVersion { get; set; }

    public virtual User Student { get; set; } = null!;

    public virtual Course Course { get; set; } = null!;
}
