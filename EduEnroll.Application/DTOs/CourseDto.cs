namespace EduEnroll.Application.DTOs;

public record CourseDto(
    int Id,
    string Title,
    int MaxCapacity,
    int CurrentEnrollment,
    DateTime StartDate,
    DateTime EndDate
);
