namespace EduEnroll.Domain.Entities;


public class User
{

    public int Id { get; set; }

    
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;


    public string PasswordHash { get; set; } = string.Empty;


    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
