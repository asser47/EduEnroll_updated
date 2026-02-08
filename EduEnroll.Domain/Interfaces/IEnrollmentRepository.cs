using EduEnroll.Domain.Entities;

namespace EduEnroll.Domain.Interfaces;

public interface IEnrollmentRepository
{
    Task<Enrollment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int studentId, int courseId, CancellationToken cancellationToken = default);
    Task<int> GetCourseEnrollmentCountAsync(int courseId, CancellationToken cancellationToken = default);
    Task<Enrollment> CreateAsync(Enrollment enrollment, CancellationToken cancellationToken = default);
    Task<bool> HasScheduleConflict(int studentId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
