using EduEnroll.Domain.Entities;

namespace EduEnroll.Domain.Interfaces;

public interface ICourseRepository
{
    Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
