using EduEnroll.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace EduEnroll.Infrastructure.Data;

public class EduEnrollDbContext : DbContext
{
    public EduEnrollDbContext(DbContextOptions<EduEnrollDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.MaxCapacity).IsRequired();
            entity.Property(e => e.CurrentEnrollmentCount).HasDefaultValue(0);
            entity.Property(e => e.StartDate).IsRequired();
            entity.Property(e => e.EndDate).IsRequired();
            entity.Property(e => e.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DateEnrolled).IsRequired();
            
            entity.Property(e => e.RowVersion).IsRowVersion();

            entity.HasOne(e => e.Student)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "John Doe",
                Email = "john.doe@example.com",
                // password is Student123! for both users if there is an error in hashing just copy password hash and replace it in DB for user
                //cause maybe hashing is different
                PasswordHash = "$2a$12$YzXOwBiAOfvQi/sOTExev.J4LMEVgZV853Ay.9x/VhuzzEINFUsFy"
            },
            new User
            {
                Id = 2,
                Name = "Asser Yehia",
                Email = "Asseryehia@example.com",
                PasswordHash = "$2a$12$YzXOwBiAOfvQi/sOTExev.J4LMEVgZV853Ay.9x/VhuzzEINFUsFy"
            }
        );

        modelBuilder.Entity<Course>().HasData(
            new Course
            {
                Id = 1,
                Title = "Introduction to Programming",
                MaxCapacity = 1,
                CurrentEnrollmentCount = 0,
                StartDate = new DateTime(2026, 3, 1, 9, 0, 0),
                EndDate = new DateTime(2026, 3, 31, 17, 0, 0)
            },
            new Course
            {
                Id = 2,
                Title = "Advanced Database Design",
                MaxCapacity = 25,
                CurrentEnrollmentCount = 0,
                StartDate = new DateTime(2026, 4, 1, 9, 0, 0),
                EndDate = new DateTime(2026, 4, 30, 17, 0, 0)
            },
            new Course
            {
                Id = 3,
                Title = "C#",
                MaxCapacity = 2,
                CurrentEnrollmentCount = 0,
                StartDate = new DateTime(2026, 4, 1, 9, 0, 0),
                EndDate = new DateTime(2026, 4, 30, 17, 0, 0)
            }
        );
    }
}
