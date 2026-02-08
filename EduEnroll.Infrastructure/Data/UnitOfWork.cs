using EduEnroll.Domain.Entities;
using EduEnroll.Domain.Interfaces;
using EduEnroll.Infrastructure.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace EduEnroll.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly EduEnrollDbContext _context;
    
    public IEnrollmentRepository Enrollments { get; }
    public ICourseRepository Courses { get; }

    public UnitOfWork(
        EduEnrollDbContext context,
        IEnrollmentRepository enrollmentRepository,
        ICourseRepository courseRepository)
    {
        _context = context;
        Enrollments = enrollmentRepository;
        Courses = courseRepository;
    }

    public async Task<int> CompleteAsync(CancellationToken ct = default)
    {
        return await _context.SaveChangesAsync(ct);
    }
}
