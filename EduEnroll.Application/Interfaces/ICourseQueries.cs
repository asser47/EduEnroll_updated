namespace EduEnroll.Application.Interfaces;

using EduEnroll.Application.DTOs;

public interface ICourseQueries
{
    Task<IEnumerable<CourseDto>> GetAllCoursesWithCountAsync(CancellationToken cancellationToken = default);
}