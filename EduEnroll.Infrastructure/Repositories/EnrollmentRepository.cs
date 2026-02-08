using EduEnroll.Domain.Entities;
using EduEnroll.Domain.Interfaces;
using EduEnroll.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EduEnroll.Infrastructure.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly EduEnrollDbContext _context;

    public EnrollmentRepository(EduEnrollDbContext context) => _context = context;

    public async Task<Enrollment?> GetByIdAsync(int id, CancellationToken ct) =>
        await _context.Enrollments.AsNoTracking()
            .Include(e => e.Course).Include(e => e.Student)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct) =>
        await _context.Enrollments.AsNoTracking()
            .Include(e => e.Course)
            .Where(e => e.StudentId == studentId).ToListAsync(ct);

    public async Task<bool> ExistsAsync(int studentId, int courseId, CancellationToken ct) =>
        await _context.Enrollments.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId, ct);

    public async Task<int> GetCourseEnrollmentCountAsync(int courseId, CancellationToken ct) =>
        await _context.Enrollments.CountAsync(e => e.CourseId == courseId, ct);

    public async Task<Enrollment> CreateAsync(Enrollment enrollment, CancellationToken ct)
    {
        await _context.Enrollments.AddAsync(enrollment, ct);
        return enrollment;
    }

    public async Task<bool> HasScheduleConflict(int studentId, DateTime start, DateTime end, CancellationToken ct) =>
        await _context.Enrollments.AsNoTracking()
            .AnyAsync(e => e.StudentId == studentId && start < e.Course.EndDate && end > e.Course.StartDate, ct);
}
