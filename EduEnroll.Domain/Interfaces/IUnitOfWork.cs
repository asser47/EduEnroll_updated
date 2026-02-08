using EduEnroll.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace EduEnroll.Domain.Interfaces;

public interface IUnitOfWork
{
    IEnrollmentRepository Enrollments { get; }
    ICourseRepository Courses { get; }

    Task<int> CompleteAsync(CancellationToken ct = default);
}
