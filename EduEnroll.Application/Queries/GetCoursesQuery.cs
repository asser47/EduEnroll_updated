using EduEnroll.Application.DTOs;
using EduEnroll.Application.Interfaces; // هنستخدم الـ Interface بتاع الاستعلامات
using MediatR;

namespace EduEnroll.Application.Queries;

public record GetCoursesQuery : IRequest<IEnumerable<CourseDto>>;

public class GetCoursesQueryHandler : IRequestHandler<GetCoursesQuery, IEnumerable<CourseDto>>
{
    private readonly ICourseQueries _courseQueries;

    public GetCoursesQueryHandler(ICourseQueries courseQueries)
    {
        _courseQueries = courseQueries;
    }

    public async Task<IEnumerable<CourseDto>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
    {
        return await _courseQueries.GetAllCoursesWithCountAsync(cancellationToken);
    }
}